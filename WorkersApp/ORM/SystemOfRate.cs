using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace WorkersApp.ORM
{
    public class SystemOfRate
    {
        public string UsefulCheck(string nameOfWorker)
        {
            using (WorkersDb db = new WorkersDb())
            {
                var worker = db.Workers.FirstOrDefault(w => w.Name == nameOfWorker);
                if (worker == null) return "Работник не найден";

                var rates = db.Rates
                    .Where(r => r.WorkerId == worker.Id)
                    .Select(r => r.RateOfWork)
                    .ToList();

                if (rates.Count == 0) return "Нет оценок";

                int count = rates.Count + 1;
                int total = 100 + rates.Sum();

                total = total / count;

                if (total <= 30)
                {
                    return "Крайне малая полезность";
                }
                else if (total <= 50)
                {
                    return "Средняя полезность";
                }
                else if (total <= 80)
                {
                    return "Полезный сотрудник";
                }
                else if (total <= 100)
                {
                    return "Отличный сотрудник";
                }
                else
                {
                    return "Отличный сотрудник";
                }
            }
        }

        public void AddRate(string nameOfWorker)
        {
            using (WorkersDb db = new WorkersDb())
            {
                var worker = db.Workers.FirstOrDefault(w => w.Name == nameOfWorker);

                if (worker == null)
                {
                    Console.WriteLine("Работник не найден");
                    return;
                }

                worker.StatusOfUseful = UsefulCheck(nameOfWorker);
                db.SaveChanges();
            }
        }

        public void SituationsWorker(int codeOfSituation, string nameOfWorker)
        {
            using (WorkersDb db = new WorkersDb())
            {
                var worker = db.Workers.FirstOrDefault(w => w.Name == nameOfWorker);
                if (worker == null) return;

                Rate rate = new Rate { WorkerId = worker.Id };

                switch (codeOfSituation)
                {
                    case 1: rate.RateOfWork = 55; break;
                    case 2: rate.RateOfWork = 70; break;
                    case 3: rate.RateOfWork = 75; break;
                    case 4: rate.RateOfWork = -10; break;
                    case 5: rate.RateOfWork = -25; break;
                    case 6: rate.RateOfWork = -35; break;
                    case 7: rate.RateOfWork = -40; break;
                    default: return;
                }

                db.Rates.Add(rate);
                db.SaveChanges();
            }
        }
    }
}