using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelReservationSystem.Models
{
    public class Room
    {
        public int Id { get; set; }                 
        public string RoomNumber { get; set; }      
        public string RoomType { get; set; }        
        public decimal PricePerNight { get; set; }  
        public int Floor { get; set; }             
        public string Status { get; set; }         

        public int Beds { get; set; }               
        public string Description { get; set; }     
        public string PhotoPath { get; set; }       

        public Room()
        {
            Status = "Available";
            Beds = 1;
            Description = string.Empty;
            PhotoPath = string.Empty;
        }
    }
}
