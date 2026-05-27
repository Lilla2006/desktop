using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp2.DbMysqlModels;

namespace WpfApp2.Repo
{
    public class TripRepo
    {
        private readonly TripsContext _context = new TripsContext();

        public IReadOnlyList<TripJavitva> GetAll()
        {
            return _context.TripJavitvas.ToList();
        }

        public int? TotalDeposit()
        {
            return _context.TripJavitvas.Sum(d => d.PaidAmount);
        }

        public void Remove(TripJavitva trip)
        {
            _context.TripJavitvas.Remove(trip);
            _context.SaveChanges();
        }

        public void Update(TripJavitva updatedTrip)
        {
            if (updatedTrip != null)
            {
                TripJavitva? exist = _context.TripJavitvas.Find(updatedTrip.Id);
                if (exist != null)
                {
                    exist.PaidAmount = updatedTrip.PaidAmount;
                    _context.SaveChanges();
                }

            }
        }

    }
}
