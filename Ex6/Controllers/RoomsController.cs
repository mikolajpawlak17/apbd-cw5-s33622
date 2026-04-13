using Ex6.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ex6.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    { 
        
        [HttpGet]
        public IActionResult GetRooms(int? minCapacity, bool? hasProjector, bool? activeOnly)
        {
            var rooms =  Data.Rooms.AsQueryable();
            if (minCapacity.HasValue)
            {
                rooms = rooms.Where(x => x.Capacity >= minCapacity.Value);
            }

            if (hasProjector.HasValue)
            {
                rooms = rooms.Where(x => x.HasProjector == hasProjector.Value);
            }

            if (activeOnly.HasValue)
            {
                rooms = rooms.Where(x => x.IsActive == activeOnly.Value);
            }
            return Ok(rooms.ToList());
        }
        
        
        [HttpGet("{id}")]
        public IActionResult GetRoomById(int id)
        {
            Room room = Data.Rooms.FirstOrDefault(x => x.Id == id);
            
            if (room == null)
            {
                return NotFound();
            }
            return Ok(room);
        }

        [HttpGet]
        [Route("building/{buildingCode}")]
        public IActionResult GetRoomByBuildingCode(string buildingCode)
        {
            var roomsInBuilding = Data.Rooms.Where(x => x.BuildingCode == buildingCode).ToList();
            
            return Ok(roomsInBuilding);
        }

        [HttpPost]
        public IActionResult CreateRoom(Room room)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            int newId = Data.Rooms.Max(x => x.Id) + 1;
            room.Id = newId;
            Data.Rooms.Add(room);
            return CreatedAtAction(nameof(GetRoomById), new { id = room.Id }, room);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRoom(int id, Room updatedRoom)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var room = Data.Rooms.FirstOrDefault(x => x.Id == id);
            if (room == null)
            {
                return NotFound();
            }
            room.Name = updatedRoom.Name;
            room.BuildingCode = updatedRoom.BuildingCode;
            room.Floor = updatedRoom.Floor;
            room.Capacity = updatedRoom.Capacity;
            room.HasProjector = updatedRoom.HasProjector;
            room.IsActive = updatedRoom.IsActive;
            
            return Ok(room);
            
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRoom(int id)
        {
            var roomToDelete = Data.Rooms.FirstOrDefault(x => x.Id == id);
            if (roomToDelete == null)
            {
                return NotFound();
            }
            if (Data.Reservations.Any(r => r.RoomId == id)) 
            {
                return Conflict("Nie można usunąć sali, która posiada rezerwacje.");
            }
            Data.Rooms.Remove(roomToDelete);
            return NoContent();
        }
        
    }
}
