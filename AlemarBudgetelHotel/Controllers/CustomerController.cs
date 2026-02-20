using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlemarBudgetelHotel.Data;
using AlemarBudgetelHotel.Models;

namespace AlemarBudgetelHotel.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms
                .Where(r => r.Status == RoomStatus.Available)
                .ToListAsync();
            return View(rooms);
        }

        public async Task<IActionResult> Rooms(string? roomType, string? duration)
        {
            var query = _context.Rooms.AsQueryable();

            if (!string.IsNullOrWhiteSpace(roomType) &&
                Enum.TryParse<RoomType>(roomType, out var parsedType))
            {
                query = query.Where(r => r.Type == parsedType);
            }

            ViewBag.SelectedType = roomType;
            ViewBag.SelectedDuration = duration;

            var rooms = await query.OrderBy(r => r.Floor).ThenBy(r => r.RoomNumber).ToListAsync();
            return View(rooms);
        }

        public async Task<IActionResult> BookRoom(int roomId)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null || room.Status != RoomStatus.Available)
            {
                TempData["Error"] = "Room is not available for booking.";
                return RedirectToAction("Rooms");
            }
            return View(room);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(
            int roomId,
            string duration,
            string guestName,
            string guestPhone,
            string? guestEmail)
        {
            Room? room = null;

            try
            {
                room = await _context.Rooms.FindAsync(roomId);
                if (room == null || room.Status != RoomStatus.Available)
                {
                    TempData["Error"] = "Room is not available for booking.";
                    return RedirectToAction("Rooms");
                }

                if (string.IsNullOrWhiteSpace(guestName) || string.IsNullOrWhiteSpace(guestPhone))
                {
                    ViewBag.Error = "Name and phone number are required.";
                    return View("BookRoom", room);
                }

                if (guestPhone.Length != 11 || !guestPhone.StartsWith("09"))
                {
                    ViewBag.Error = "Invalid phone number. Must be 11 digits starting with 09.";
                    return View("BookRoom", room);
                }

                if (string.IsNullOrWhiteSpace(duration))
                {
                    ViewBag.Error = "Please select a duration.";
                    return View("BookRoom", room);
                }

                DurationOption durationOption;
                decimal totalAmount;
                int hours;

                switch (duration)
                {
                    case "0":
                        durationOption = DurationOption.ThreeHours;
                        totalAmount = room.Price3Hours;
                        hours = 3;
                        break;
                    case "1":
                        durationOption = DurationOption.TwelveHours;
                        totalAmount = room.Price12Hours;
                        hours = 12;
                        break;
                    case "2":
                        durationOption = DurationOption.TwentyFourHours;
                        totalAmount = room.Price24Hours;
                        hours = 24;
                        break;
                    default:
                        ViewBag.Error = "Invalid duration selected.";
                        return View("BookRoom", room);
                }

                guestName = guestName.Trim();
                guestPhone = guestPhone.Trim();
                guestEmail = string.IsNullOrWhiteSpace(guestEmail) ? null : guestEmail.Trim();

                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.PhoneNumber == guestPhone);

                if (customer == null)
                {
                    customer = new Customer
                    {
                        FullName = guestName,
                        PhoneNumber = guestPhone,
                        Email = guestEmail,
                        CreatedAt = DateTime.Now
                    };
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    customer.FullName = guestName;
                    if (guestEmail != null)
                        customer.Email = guestEmail;
                    await _context.SaveChangesAsync();
                }

                var checkIn = DateTime.Now;
                var checkOut = checkIn.AddHours(hours);

                var reservation = new Reservation
                {
                    CustomerId = customer.CustomerId,
                    RoomId = roomId,
                    CheckInDateTime = checkIn,
                    CheckOutDateTime = checkOut,
                    Duration = durationOption,
                    NumberOfGuests = 1,
                    SpecialRequests = string.Empty,
                    Status = ReservationStatus.Pending,   // room stays Available
                    TotalAmount = totalAmount,
                    CreatedAt = DateTime.Now
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();

                return RedirectToAction("Payment", new { reservationId = reservation.ReservationId });
            }
            catch (DbUpdateException dbEx)
            {
                var msg = dbEx.InnerException?.Message ?? dbEx.Message;
                if (room != null) { ViewBag.Error = $"Database error: {msg}"; return View("BookRoom", room); }
                TempData["Error"] = $"Database error: {msg}";
                return RedirectToAction("BookRoom", new { roomId });
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                if (room != null) { ViewBag.Error = $"Reservation failed: {msg}"; return View("BookRoom", room); }
                TempData["Error"] = $"Reservation failed: {msg}";
                return RedirectToAction("BookRoom", new { roomId });
            }
        }

        public async Task<IActionResult> Payment(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation == null)
            {
                TempData["Error"] = "Reservation not found.";
                return RedirectToAction("Rooms");
            }

            return View(reservation);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmPayment(
            int reservationId,
            string gcashReferenceNumber,
            string gcashPhoneNumber)
        {
            try
            {
                var reservation = await _context.Reservations
                    .Include(r => r.Room)
                    .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

                if (reservation == null)
                {
                    TempData["Error"] = "Reservation not found.";
                    return RedirectToAction("Rooms");
                }

                // ── Validate reference number ─────────────────────────────────
                if (string.IsNullOrWhiteSpace(gcashReferenceNumber) ||
                    gcashReferenceNumber.Length != 13 ||
                    !gcashReferenceNumber.All(char.IsDigit))
                {
                    TempData["Error"] = "Invalid GCash reference number. Must be exactly 13 digits.";
                    return RedirectToAction("Payment", new { reservationId });
                }

                // ── Validate phone number ─────────────────────────────────────
                if (string.IsNullOrWhiteSpace(gcashPhoneNumber) ||
                    gcashPhoneNumber.Length != 11 ||
                    !gcashPhoneNumber.StartsWith("09"))
                {
                    TempData["Error"] = "Invalid GCash phone number. Must be 11 digits starting with 09.";
                    return RedirectToAction("Payment", new { reservationId });
                }

                // ── Confirm reservation & mark room Occupied ──────────────────
                reservation.Status = ReservationStatus.Confirmed;
                reservation.Room.Status = RoomStatus.Occupied;

                // ── Create payment record — ALL non-nullable fields filled ─────
                var payment = new Payment
                {
                    ReservationId = reservation.ReservationId,
                    Amount = reservation.TotalAmount,
                    PaymentMethod = "GCash",
                    GCashReferenceNumber = gcashReferenceNumber,
                    GCashPhoneNumber = gcashPhoneNumber,          // ← FIX: was missing
                    Status = PaymentStatus.Completed,
                    TransactionReference = $"GCASH-{gcashReferenceNumber}",
                    CreatedAt = DateTime.Now,
                    PaidAt = DateTime.Now
                };

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Booking Confirmed! Reservation #{reservation.ReservationId} | GCash Ref: {gcashReferenceNumber}";
                return RedirectToAction("BookingSuccess", new { reservationId = reservation.ReservationId });
            }
            catch (DbUpdateException dbEx)
            {
                var msg = dbEx.InnerException?.Message ?? dbEx.Message;
                TempData["Error"] = $"Payment failed: {msg}";
                return RedirectToAction("Payment", new { reservationId });
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException?.Message ?? ex.Message;
                TempData["Error"] = $"Payment confirmation failed: {msg}";
                return RedirectToAction("Payment", new { reservationId });
            }
        }

        public async Task<IActionResult> BookingSuccess(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Customer)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation == null)
                return RedirectToAction("Rooms");

            return View(reservation);
        }

        public async Task<IActionResult> MyReservations()
        {
            // If you add customer session support later, filter by session customer
            var reservations = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Customer)
                .Include(r => r.Payment)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(reservations);
        }
    }
}