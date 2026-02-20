using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate
{
    internal class Ad
    {
        public int Area { get; set; }
        public Category Category { get; set; }
        public DateTime CreateAt { get; set; }
        public string Description { get; set; }
        public int Floors { get; set; }
        public bool FreeOfCharge { get; set; }
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string LatLong { get; set; }
        public int Rooms { get; set; }
        public Seller Seller { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }

        public Ad(int area, Category category, DateTime createAt, string description, int floors, bool freeOfCharge, int id, string imageUrl, string latLong, int rooms, Seller seller, double lat, double lon)
        {
            Area = area;
            Category = category;
            CreateAt = createAt;
            Description = description;
            Floors = floors;
            FreeOfCharge = freeOfCharge;
            Id = id;
            ImageUrl = imageUrl;
            LatLong = latLong;
            Rooms = rooms;
            Seller = seller;
            Lat = lat;
            Lon = lon;
        }

        public static List<Ad> LoadFromCsv(string fileName = "realestates.csv")
        {
            List<Ad> ads = new List<Ad>();
            var lines = File.ReadAllLines(fileName);

            for (int i = 1; i < lines.Length; i++) // 1-től indul!
            {
                var values = lines[i].Split(';');

                var coords = values[2].Split(',');

                double lat = double.Parse(coords[0].Trim().Replace('.', ','));
                double lon = double.Parse(coords[1].Trim().Replace('.', ','));

                var ad = new Ad(
                    int.Parse(values[4]),
                    new Category(int.Parse(values[12]), values[13]),
                    DateTime.Parse(values[8]),
                    values[5],
                    int.Parse(values[3]),
                    values[6] == "1",
                    int.Parse(values[0]),
                    values[7],
                    values[2],
                    int.Parse(values[1]),
                    new Seller(
                        int.Parse(values[9]),
                        values[10],
                        values[11]),
                    lat,
                    lon
                );

                ads.Add(ad);
            }

            return ads;
        }


        public double DistanceTo(double lat, double lon)
        {
            double dx = Lat - lat;
            double dy = Lon - lon;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
