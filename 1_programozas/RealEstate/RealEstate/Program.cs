using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ads = Ad.LoadFromCsv("realestates.csv");
            Task1(ads);
            Task2(ads);
        }

        //Határozza meg és írja ki a minta szerint az eladásra kínált földszinti ingatlanok átlagos alapterületét! Az eredményt a minta alapján két tizedesjegy pontossággal írja ki!
        static void Task1(List<Ad> ads)
        {
            

            var groundFloorAds = ads.Where(ad => ad.Floors == 0).ToList();

            if (groundFloorAds.Any())
            {
                var averageArea = groundFloorAds.Average(ad => ad.Area);
                Console.WriteLine($"1. Földszinti ingatlanok átlagos alapterülete: {averageArea:F2} m2");
            }
        }

        //A Mesevár óvoda Budán a 47.4164220114023, 19.066342425796986 GPS koordinátán helyezkedik el. Keresse ki és írja ki a minta alapján annak a tehermentes ingatlannak az adatait, melyik a legközelebb van légvonalban a Mesevár óvodához!
        static void Task2(List<Ad> ads)
        {
            double kindergartenLat = 47.4164220114023;
            double kindergartenLon = 19.066342425796986;

            var closestAd = ads
                .Where(ad => ad.FreeOfCharge)
                .OrderBy(ad => ad.DistanceTo(kindergartenLat, kindergartenLon))
                .FirstOrDefault();

            if (closestAd != null)
            {
                Console.WriteLine("2. Mesevár ovodához légvonalban legközelebbi tehermentes ingatlan adatai::");
                Console.WriteLine($"Eladó neve: {closestAd.Seller.Name} \nEladó telefonja: {closestAd.Seller.Phone} \nAlapterület: {closestAd.Area} \nSzobák száma: {closestAd.Rooms}");
            }
        }
    }
}
