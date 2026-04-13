namespace Ex6.Models;

public static class Data
{
    public static List<Room> Rooms = new List<Room>()
    {
        new Room
        {
            Id = 1, Name = "Room 1", BuildingCode = "B", Floor = 1, Capacity = 20, HasProjector = true, IsActive = true
        },
        new Room
        {
            Id = 2, Name = "Room 2", BuildingCode = "B", Floor = 2, Capacity = 10, HasProjector = false, IsActive = true
        },
        new Room
        {
            Id = 3, Name = "Room 3",  BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = false, IsActive = false
        },
        new Room
        {
            Id = 4, Name = "Room 4",   BuildingCode = "B", Floor = 4, Capacity = 20, HasProjector = true, IsActive = true
        },
        new Room
        {
            Id = 5, Name = "Room 5",  BuildingCode = "A", Floor = 3, Capacity = 40, HasProjector = true, IsActive = true
        }
    };
    
    public static List<Reservation> Reservations = new List<Reservation>
    {
        new Reservation
        {
            Id = 1, RoomId = 4, OrganizerName = "Jan Nowak", Topic = "Szkolenie", Date = new DateTime(2026, 04, 11), StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 30, 0), Status = "confirmed"
        },
        new Reservation
        {
            Id = 2, RoomId = 2, OrganizerName = "Michał Kwiatkowski", Topic = "Wykład", Date = new DateTime(2026, 05, 10), StartTime = new TimeSpan(9, 30, 0), EndTime = new TimeSpan(12, 0, 0), Status = "planned"
        },
        new Reservation
        {
            Id = 3, RoomId = 1, OrganizerName = "Andrzej Bliski", Topic = "Warsztaty", Date = new DateTime(2026, 06, 08), StartTime = new TimeSpan(8, 30, 0), EndTime = new TimeSpan(11, 0, 0), Status = "cancelled"
        },
        new Reservation
        {
            Id = 4, RoomId = 3, OrganizerName = "Jan Daleki", Topic = "Kurs", Date = new DateTime(2026, 04, 22), StartTime = new TimeSpan(11, 0, 0), EndTime = new TimeSpan(12, 30, 0), Status = "confirmed"
        },
        new Reservation
        {
            Id = 5, RoomId = 5, OrganizerName = "Marcin Kun", Topic = "Szkolenie", Date = new DateTime(2026, 05, 19), StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(13, 0, 0), Status = "cancelled"
        },
        new Reservation
        {
            Id = 6, RoomId = 4, OrganizerName = "Tomek Reszki", Topic = "Prezentacja", Date = new DateTime(2026, 04, 30), StartTime = new TimeSpan(14, 0, 0), EndTime = new TimeSpan(15, 0, 0), Status = "planned"
        },
    };
}