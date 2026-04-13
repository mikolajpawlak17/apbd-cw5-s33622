using Ex6.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ex6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetReservations(DateTime? date, string? status, int? roomId)
        {
            var reservations = Data.Reservations.AsQueryable();

            if (date.HasValue)
            {
                reservations = reservations.Where(x => x.Date == date.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                reservations = reservations.Where(x => x.Status == status);
            }

            if (roomId.HasValue)
            {
                reservations = reservations.Where(x => x.RoomId == roomId.Value);
            }
            return Ok(reservations.ToList());
            
        }

        [HttpGet("{id}")]
        public IActionResult GetReservationById(int id)
        {
            Reservation reservation = Data.Reservations.FirstOrDefault(r => r.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }
            return Ok(reservation);
        }

        [HttpPost]
        public IActionResult CreateReservation(Reservation reservation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (reservation.EndTime <= reservation.StartTime)
            {
                return BadRequest("Godzina zakończenia musi być po godzinie rozpoczęcia");
            }
            
            var room = Data.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
            if (room == null)
            {
                return NotFound("Taka sala nie istenieje");
            }

            if (!room.IsActive)
            {
                return BadRequest("Nie mozna zarezerwować nieaktywnej sali");
            }
            
            bool ifActive = Data.Reservations.Any(r => r.RoomId == reservation.RoomId &&
                                                   r.Date.Date == reservation.Date.Date &&
                                                   r.StartTime < reservation.EndTime &&
                                                   reservation.StartTime < r.EndTime);
            if (ifActive)
            {
                return Conflict("Sala jest już zajęta w tym terminie");
            }
                
            
            int newId = Data.Reservations.Max(x => x.Id) + 1;
            reservation.Id = newId;
            Data.Reservations.Add(reservation);
            return CreatedAtAction(nameof(GetReservationById), new { id = reservation.Id }, reservation);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateReservation(int id, Reservation updatedReservation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var reservation = Data.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }
            reservation.RoomId =  updatedReservation.RoomId;
            reservation.OrganizerName =  updatedReservation.OrganizerName;
            reservation.Topic = updatedReservation.Topic;
            reservation.Date = updatedReservation.Date;
            reservation.StartTime = updatedReservation.StartTime;
            reservation.EndTime = updatedReservation.EndTime;
            reservation.Status = updatedReservation.Status;
            
            return Ok(reservation);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteReservation(int id)
        {
            var reservationToDelete = Data.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservationToDelete == null)
            {
                return NotFound();
            }
            Data.Reservations.Remove(reservationToDelete);
            return NoContent();
        }
        
        
    }
}
