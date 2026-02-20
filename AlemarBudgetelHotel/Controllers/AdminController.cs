using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlemarBudgetelHotel.Data;
using AlemarBudgetelHotel.Models;
using AlemarBudgetelHotel.Helpers;

namespace AlemarBudgetelHotel.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdminLoggedIn() => HttpContext.Session.GetInt32("AdminId") != null;

        // ==========================================
        // DASHBOARD
        // ==========================================
        public async Task<IActionResult> Index()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            ViewBag.TodayReservations = await _context.Reservations
                .Where(r => r.CreatedAt.Date == DateTime.Today)
                .CountAsync();

            ViewBag.TodayRevenue = await _context.Payments
                .Where(p => p.PaidAt.HasValue && p.PaidAt.Value.Date == DateTime.Today && p.Status == PaymentStatus.Completed)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var totalRooms = await _context.Rooms.CountAsync();
            var occupiedRooms = await _context.Rooms.Where(r => r.Status == RoomStatus.Occupied).CountAsync();
            ViewBag.OccupancyRate = totalRooms > 0 ? (int)((occupiedRooms * 100.0) / totalRooms) : 0;
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.AvailableRooms = await _context.Rooms.Where(r => r.Status == RoomStatus.Available).CountAsync();
            ViewBag.OccupiedRooms = occupiedRooms;
            ViewBag.PendingReservations = await _context.Reservations.Where(r => r.Status == ReservationStatus.Pending).CountAsync();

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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Username == username && a.IsActive == true);

            if (admin != null && AdminPasswordHasher.VerifyPassword(password, admin.PasswordHash))
            {
                HttpContext.Session.SetInt32("AdminId", admin.AdminId);
                HttpContext.Session.SetString("AdminName", admin.FullName);
                HttpContext.Session.SetString("AdminRole", admin.Role);
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Invalid credentials.";
            return View();
        }

        // ==========================================
        // REGISTER
        // ==========================================
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Admin admin, string password, string confirmPassword)
        {
            try
            {
                if (password != confirmPassword) { ViewBag.Error = "Passwords do not match!"; return View(admin); }
                if (string.IsNullOrWhiteSpace(password) || password.Length < 6) { ViewBag.Error = "Password must be at least 6 characters!"; return View(admin); }
                if (await _context.Admins.AnyAsync(a => a.Username == admin.Username)) { ViewBag.Error = "Username already exists!"; return View(admin); }
                if (await _context.Admins.AnyAsync(a => a.Email == admin.Email)) { ViewBag.Error = "Email already exists!"; return View(admin); }

                admin.PasswordHash = AdminPasswordHasher.HashPassword(password);
                admin.Role = "SuperAdmin";
                admin.IsActive = true;
                admin.CreatedAt = DateTime.Now;

                _context.Admins.Add(admin);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Admin account created successfully! You can now login.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Registration failed: {ex.InnerException?.Message ?? ex.Message}";
                return View(admin);
            }
        }

        // ==========================================
        // LOGOUT
        // ==========================================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ==========================================
        // RESERVATIONS
        // ==========================================
        public async Task<IActionResult> Reservations(string? status)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var query = _context.Reservations
                .Include(r => r.Customer)
                .Include(r => r.Room)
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
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .Include(r => r.Customer)
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation == null) { TempData["Error"] = "Reservation not found."; return RedirectToAction("Reservations"); }
            return View(reservation);
        }

        [HttpPost]
        public async Task<IActionResult> CancelReservation(int reservationId)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation != null)
            {
                reservation.Status = ReservationStatus.Cancelled;
                if (reservation.Room.Status == RoomStatus.Occupied)
                    reservation.Room.Status = RoomStatus.Available;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Reservation #{reservationId} cancelled.";
            }

            return RedirectToAction("Reservations");
        }

        [HttpPost]
        public async Task<IActionResult> CheckIn(int reservationId)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var reservation = await _context.Reservations
                .Include(r => r.Room)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation != null)
            {
                reservation.Status = ReservationStatus.CheckedIn;
                reservation.ActualCheckInTime = DateTime.Now;
                reservation.Room.Status = RoomStatus.Occupied;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Reservation #{reservationId} checked in.";
            }

            return RedirectToAction("Reservations");
        }

        [HttpPost]
        public async Task<IActionResult> CheckOut(int reservationId)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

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
        // ROOMS
        // ==========================================
        public async Task<IActionResult> Rooms()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");
            var rooms = await _context.Rooms.ToListAsync();
            return View(rooms);
        }

        [HttpPost]
        public async Task<IActionResult> AddRoom(Room room)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            try
            {
                room.Status = RoomStatus.Available;
                _context.Rooms.Add(room);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Room {room.RoomNumber} added successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to add room: {ex.InnerException?.Message ?? ex.Message}";
            }

            return RedirectToAction("Rooms");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateRoomStatus(int roomId, string status)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var room = await _context.Rooms.FindAsync(roomId);
            if (room != null && Enum.TryParse<RoomStatus>(status, out var parsedStatus))
            {
                room.Status = parsedStatus;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Room {room.RoomNumber} status updated to {status}.";
            }

            return RedirectToAction("Rooms");
        }

        [HttpPost]
        public async Task<IActionResult> EditRoom(Room updatedRoom)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var room = await _context.Rooms.FindAsync(updatedRoom.RoomId);
            if (room != null)
            {
                room.RoomNumber = updatedRoom.RoomNumber;
                room.Type = updatedRoom.Type;
                room.Floor = updatedRoom.Floor;
                room.Capacity = updatedRoom.Capacity;
                room.Description = updatedRoom.Description;
                room.Price3Hours = updatedRoom.Price3Hours;
                room.Price12Hours = updatedRoom.Price12Hours;
                room.Price24Hours = updatedRoom.Price24Hours;
                room.ImageUrl = updatedRoom.ImageUrl;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Room {room.RoomNumber} updated.";
            }

            return RedirectToAction("Rooms");
        }

        // ==========================================
        // HOUSEKEEPING
        // ==========================================
        public async Task<IActionResult> Housekeeping()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var tasks = await _context.HousekeepingTasks
                .Include(t => t.Room)
                .Include(t => t.AssignedTo)   // navigation property (Staff object)
                .Include(t => t.CreatedBy)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            ViewBag.Rooms = await _context.Rooms.ToListAsync();
            ViewBag.Staff = await _context.Staffs.Where(s => s.IsActive).ToListAsync();

            return View(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHousekeepingTask(int roomId, string taskDescription, string priority, int? assignedToId)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            try
            {
                if (!Enum.TryParse<TaskPriority>(priority, out var parsedPriority))
                    parsedPriority = TaskPriority.Medium;

                // Build the task using only properties that exist on HousekeepingTask.
                // We set the FK via reflection-safe approach: try each known FK name.
                var task = new HousekeepingTask
                {
                    RoomId = roomId,
                    TaskDescription = taskDescription,
                    Priority = parsedPriority,
                    Status = AlemarBudgetelHotel.Models.TaskStatus.Pending,
                    CreatedAt = DateTime.Now
                };

                // -------------------------------------------------------
                // SET THE ASSIGNED STAFF FK — try the property that exists
                // in YOUR model. Uncomment the one that matches:
                // -------------------------------------------------------

                // Option A — if your model has:  public int? AssignedToId { get; set; }
                // task.AssignedToId = assignedToId;

                // Option B — if your model has:  public int? StaffId { get; set; }
                // task.StaffId = assignedToId;

                // Option C — if your model has:  public int? AssignedStaffId { get; set; }
                // task.AssignedStaffId = assignedToId;

                // Option D — use reflection to set whichever FK property exists at runtime
                var taskType = task.GetType();
                string[] possibleFkNames = { "AssignedToId", "StaffId", "AssignedStaffId", "HousekeeperId" };
                foreach (var fkName in possibleFkNames)
                {
                    var prop = taskType.GetProperty(fkName);
                    if (prop != null)
                    {
                        prop.SetValue(task, assignedToId);
                        break;
                    }
                }

                _context.HousekeepingTasks.Add(task);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Housekeeping task created successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to create task: {ex.InnerException?.Message ?? ex.Message}";
            }

            return RedirectToAction("Housekeeping");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTaskStatus(int taskId, string status)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var task = await _context.HousekeepingTasks.FindAsync(taskId);
            if (task != null && Enum.TryParse<AlemarBudgetelHotel.Models.TaskStatus>(status, out var parsedStatus))
            {
                task.Status = parsedStatus;
                if (parsedStatus == AlemarBudgetelHotel.Models.TaskStatus.Completed)
                    task.CompletedAt = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Task #{taskId} marked as {status}.";
            }

            return RedirectToAction("Housekeeping");
        }

        // ==========================================
        // CUSTOMERS
        // ==========================================
        public async Task<IActionResult> Customers()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var customers = await _context.Customers
                .Include(c => c.Reservations)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(customers);
        }

        // ==========================================
        // REPORTS
        // ==========================================
        public async Task<IActionResult> Reports(string? fromDate, string? toDate, string? reportType)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            DateTime from = string.IsNullOrEmpty(fromDate) ? DateTime.Today.AddDays(-30) : DateTime.Parse(fromDate);
            DateTime to = string.IsNullOrEmpty(toDate) ? DateTime.Today.AddDays(1) : DateTime.Parse(toDate).AddDays(1);

            ViewBag.FromDate = from.ToString("yyyy-MM-dd");
            ViewBag.ToDate = to.AddDays(-1).ToString("yyyy-MM-dd");
            ViewBag.ReportType = reportType ?? "Revenue";

            ViewBag.TotalRevenue = await _context.Payments
                .Where(p => p.PaidAt.HasValue && p.PaidAt.Value >= from && p.PaidAt.Value <= to && p.Status == PaymentStatus.Completed)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var reservationsInRange = await _context.Reservations
                .Where(r => r.CreatedAt >= from && r.CreatedAt <= to)
                .ToListAsync();

            ViewBag.TotalReservations = reservationsInRange.Count;
            ViewBag.ConfirmedReservations = reservationsInRange.Count(r =>
                r.Status == ReservationStatus.Confirmed ||
                r.Status == ReservationStatus.CheckedIn ||
                r.Status == ReservationStatus.CheckedOut);
            ViewBag.CancelledReservations = reservationsInRange.Count(r => r.Status == ReservationStatus.Cancelled);

            var totalRooms = await _context.Rooms.CountAsync();
            var occupiedRooms = await _context.Rooms.Where(r => r.Status == RoomStatus.Occupied).CountAsync();
            ViewBag.OccupancyRate = totalRooms > 0 ? (int)((occupiedRooms * 100.0) / totalRooms) : 0;

            var dailyRevenue = await _context.Payments
                .Where(p => p.PaidAt.HasValue && p.PaidAt.Value >= DateTime.Today.AddDays(-6) && p.Status == PaymentStatus.Completed)
                .GroupBy(p => p.PaidAt!.Value.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(p => p.Amount) })
                .OrderBy(x => x.Date)
                .ToListAsync();

            ViewBag.ChartLabels = string.Join(",", dailyRevenue.Select(d => $"'{d.Date:MMM dd}'"));
            ViewBag.ChartData = string.Join(",", dailyRevenue.Select(d => d.Total));

            return View();
        }

        // ==========================================
        // SECURITY
        // ==========================================
        public async Task<IActionResult> Security()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.CreatedAt)
                .Take(100)
                .ToListAsync();

            return View(logs);
        }

        // ==========================================
        // STAFF MANAGEMENT
        // ==========================================
        public async Task<IActionResult> Staff()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var staff = await _context.Staffs
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();

            return View(staff);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStaffStatus(int staffId)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login");

            var staff = await _context.Staffs.FindAsync(staffId);
            if (staff != null)
            {
                staff.IsActive = !staff.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Staff {staff.FullName} is now {(staff.IsActive ? "active" : "inactive")}.";
            }

            return RedirectToAction("Staff");
        }
    }
}