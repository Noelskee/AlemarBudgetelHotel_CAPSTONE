using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlemarBudgetelHotel.Data;
using AlemarBudgetelHotel.Models;
using AlemarBudgetelHotel.Helpers;

namespace AlemarBudgetelHotel.Controllers
{
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsStaffLoggedIn() => HttpContext.Session.GetInt32("StaffId") != null;

        // ==========================================
        // DASHBOARD
        // ==========================================
        public async Task<IActionResult> Index()
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            ViewBag.TodayReservations = await _context.Reservations
                .Where(r => r.CreatedAt.Date == DateTime.Today).CountAsync();
            ViewBag.PendingReservations = await _context.Reservations
                .Where(r => r.Status == ReservationStatus.Pending).CountAsync();
            ViewBag.AvailableRooms = await _context.Rooms
                .Where(r => r.Status == RoomStatus.Available).CountAsync();
            ViewBag.OccupiedRooms = await _context.Rooms
                .Where(r => r.Status == RoomStatus.Occupied).CountAsync();

            var recentReservations = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Customer)
                .Include(r => r.Payment)
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToListAsync();

            return View(recentReservations);
        }

        // ==========================================
        // LOGIN
        // ==========================================
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var staff = await _context.Staffs
                .FirstOrDefaultAsync(s => s.Username == username && s.IsActive);

            if (staff != null && StaffPasswordHasher.VerifyPassword(password, staff.PasswordHash))
            {
                HttpContext.Session.SetInt32("StaffId", staff.StaffId);
                HttpContext.Session.SetString("StaffName", staff.FullName);
                HttpContext.Session.SetString("StaffRole", staff.Role.ToString());
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        // ==========================================
        // REGISTER
        // ==========================================
        [HttpGet]
        public IActionResult Register() => View(new Staff());

        [HttpPost]
        public async Task<IActionResult> Register(Staff staff, string password, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                { ViewBag.Error = "Password must be at least 6 characters."; return View(staff); }

                if (password != confirmPassword)
                { ViewBag.Error = "Passwords do not match!"; return View(staff); }

                if (await _context.Staffs.AnyAsync(s => s.Username == staff.Username))
                { ViewBag.Error = "Username already exists!"; return View(staff); }

                if (await _context.Staffs.AnyAsync(s => s.Email == staff.Email))
                { ViewBag.Error = "Email already exists!"; return View(staff); }

                staff.PasswordHash = StaffPasswordHasher.HashPassword(password);
                staff.IsActive = true;
                staff.CreatedAt = DateTime.Now;

                _context.Staffs.Add(staff);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Staff account created successfully! You can now login.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Registration failed: {ex.InnerException?.Message ?? ex.Message}";
                return View(staff);
            }
        }

        // ==========================================
        // RESERVATIONS
        // ==========================================
        public async Task<IActionResult> Reservations(string? status)
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var query = _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Customer)
                .Include(r => r.Payment)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReservationStatus>(status, out var parsedStatus))
                query = query.Where(r => r.Status == parsedStatus);

            var reservations = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
            ViewBag.CurrentFilter = status;
            return View(reservations);
        }

        public async Task<IActionResult> ReservationDetails(int reservationId)
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Customer)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation == null) { TempData["Error"] = "Reservation not found."; return RedirectToAction("Reservations"); }
            return View(reservation);
        }

        // ==========================================
        // CHECK IN
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CheckIn(int reservationId)
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation != null)
            {
                reservation.Status = ReservationStatus.CheckedIn;
                reservation.ActualCheckInTime = DateTime.Now;
                reservation.Room.Status = RoomStatus.Occupied;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Reservation #{reservationId} checked in successfully.";
            }

            return RedirectToAction("Reservations");
        }

        // ==========================================
        // CHECK OUT
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> CheckOut(int reservationId)
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation != null)
            {
                reservation.Status = ReservationStatus.CheckedOut;
                reservation.ActualCheckOutTime = DateTime.Now;
                reservation.Room.Status = RoomStatus.Available;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Reservation #{reservationId} checked out. Room is now available.";
            }

            return RedirectToAction("Reservations");
        }

        // ==========================================
        // VERIFY PAYMENT
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> VerifyPayment(int reservationId)
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation?.Payment != null)
            {
                reservation.Payment.Status = PaymentStatus.Completed;
                reservation.Status = ReservationStatus.Confirmed;
                // KEY: Only mark Occupied once payment is verified/confirmed
                reservation.Room.Status = RoomStatus.Occupied;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Payment for Reservation #{reservationId} verified. Room marked as Occupied.";
            }

            return RedirectToAction("Reservations");
        }

        // ==========================================
        // ROOMS
        // ==========================================
        public async Task<IActionResult> Rooms()
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");
            var rooms = await _context.Rooms.ToListAsync();
            return View(rooms);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRoomStatus(int roomId, string status)
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var room = await _context.Rooms.FindAsync(roomId);
            if (room != null && Enum.TryParse<RoomStatus>(status, out var parsedStatus))
            {
                room.Status = parsedStatus;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Room {room.RoomNumber} status updated.";
            }

            return RedirectToAction("Rooms");
        }

        // ==========================================
        // CUSTOMERS
        // ==========================================
        public async Task<IActionResult> Customers()
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var customers = await _context.Customers
                .Include(c => c.Reservations)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(customers);
        }

        // ==========================================
        // HOUSEKEEPING (view only for staff)
        // ==========================================
        public async Task<IActionResult> Housekeeping()
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var tasks = await _context.HousekeepingTasks
                .Include(t => t.Room)
                .Include(t => t.AssignedTo)
                .Include(t => t.CreatedBy)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewBag.Rooms = await _context.Rooms.ToListAsync();
            ViewBag.Staff = await _context.Staffs.Where(s => s.IsActive).ToListAsync();

            return View(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTaskStatus(int taskId, string status)
        {
            if (!IsStaffLoggedIn()) return RedirectToAction("Login");

            var task = await _context.HousekeepingTasks.FindAsync(taskId);
            if (task != null && Enum.TryParse<AlemarBudgetelHotel.Models.TaskStatus>(status, out var parsedStatus))
            {
                task.Status = parsedStatus;
                if (parsedStatus == AlemarBudgetelHotel.Models.TaskStatus.Completed)
                    task.CompletedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Task #{taskId} updated to {status}.";
            }

            return RedirectToAction("Housekeeping");
        }

        // ==========================================
        // LOGOUT
        // ==========================================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}