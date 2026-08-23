using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;


namespace WorkersApp.ORM
{
    public class DbCRUD
    {
        public DashboardStats GetDashboardStats()
        {
            using (WorkersDb db = new WorkersDb())
            {
                int workplacesCount = db.Workplaces.Count();
                int workersCount = db.Workers.Count();

                
                int jobTypesCount = db.Workers
                    .Select(w => w.TypeOfWork)
                    .Where(t => !string.IsNullOrEmpty(t))
                    .Distinct()
                    .Count();

                
                var workersWithRates = db.Rates.Select(r => r.WorkerId).Distinct().ToList();
                int newWorkers = db.Workers.Count(w => !workersWithRates.Contains(w.Id));

                return new DashboardStats
                {
                    TotalWorkplaces = workplacesCount,
                    TotalWorkers = workersCount,
                    TotalJobTypes = jobTypesCount,
                    NewWorkersCount = newWorkers
                };
            }
        }
        public List<string> GetWorkerRatings(int workerId)
        {
            using (WorkersDb db = new WorkersDb())
            {
                return db.Rates
                    .Where(r => r.WorkerId == workerId)
                    .Select(r => $"{r.Id}: {r.RateOfWork}")
                    .ToList();
            }
        }
        public void RemoveWorkerRating(int id)
        {
            using (WorkersDb db = new WorkersDb())
            {
                
                var rate = db.Rates.FirstOrDefault(r => r.Id == id);

                if (rate != null)
                {
                    
                    int workerId = rate.WorkerId;

                    
                    db.Rates.Remove(rate);
                    db.SaveChanges();

                    
                    var worker = db.Workers.FirstOrDefault(w => w.Id == workerId);
                    if (worker != null)
                    {
                        SystemOfRate sor = new SystemOfRate();
                       
                        worker.StatusOfUseful = sor.UsefulCheck(worker.Name);
                        db.SaveChanges();
                    }
                }
            }
        }
        public Dictionary<string, double> GetWorkplaceStats()
        {
            var stats = new Dictionary<string, double>();

            try
            {
                using (WorkersDb db = new WorkersDb())
                {
                    var workplaces = db.Workplaces.ToList();
                    if (workplaces == null) return stats;

                    foreach (var wp in workplaces)
                    {
                        var workers = db.Workers.Where(w => w.WorkplaceId == wp.Id).ToList();
                        if (!workers.Any())
                        {
                            stats[wp.Name] = 0;
                            continue;
                        }

                        var workerIds = workers.Select(w => w.Id).ToList();
                        var rates = db.Rates.Where(r => workerIds.Contains(r.WorkerId)).Select(r => r.RateOfWork).ToList();

                        double avg = rates.Any() ? rates.Average() : 0;
                        stats[wp.Name] = Math.Round(avg, 1);
                    }
                }
            }
            catch
            {
                
            }

            return stats;
        }

        public async Task AddWorkPlace(string name)
        {
            using (WorkersDb db = new WorkersDb())
            {
                Workplace wp = new Workplace { Name = name };

                await db.Workplaces.AddAsync(wp); 
                await db.SaveChangesAsync(); 
            }
        }

        
        public async Task RemoveWorkPlace(string name)
        {
            using (WorkersDb db = new WorkersDb())
            {
                
                var workplace = await db.Workplaces.FirstOrDefaultAsync(w => w.Name == name);

                if (workplace != null)
                {
                    db.Workplaces.Remove(workplace);
                    await db.SaveChangesAsync();
                }
            }
        }

    
        public async Task<List<Workplace>> CheckWorkPlaces()
        {
            using (WorkersDb db = new WorkersDb())
            {
                return await db.Workplaces.ToListAsync();
            }
        }


        public async Task AddWorker(string name, string typeOfWork, int age, string description, string workplaceName)
        {
            using (WorkersDb db = new WorkersDb())
            {

                var wk = await db.Workplaces.FirstOrDefaultAsync(w => w.Name == workplaceName);

                if (wk != null)
                {
                    if(age < 0) {
                         MessageBox.Show(
                           "Возраст должен быть больше 0!", 
                           "Ошибка валидации",             
                           MessageBoxButton.OK,            
                           MessageBoxImage.Error           
                                        
                          ); ;
                        return ;
                    }
                    var worker = new Worker
                    {

                        Age = age,
                        Description = description,
                        Name = name,
                        TypeOfWork = typeOfWork


                    };


                    if (wk.WorkerList == null)
                    {
                        wk.WorkerList = new List<Worker>();
                    }

                    wk.WorkerList.Add(worker);

                   
                    await db.SaveChangesAsync();
                }
            }
        }
        public async Task RemoveWorker(string workerName)
        {
            using (WorkersDb db = new WorkersDb())
            {
                var worker = db.Workers.FirstOrDefault(w => w.Name == workerName);
                if (worker != null)
                {
                    
                    var rates = db.Rates.Where(r => r.WorkerId == worker.Id).ToList();
                    db.Rates.RemoveRange(rates);

                    
                    db.Workers.Remove(worker);
                    await db.SaveChangesAsync();
                }
            }
        }
        public List<Worker> CheckWorker(string nameWorkplace)
        {
            using(WorkersDb db = new WorkersDb()) {

                var cheker = db.Workplaces.FirstOrDefault(w => w.Name == nameWorkplace);
               
                var worker = db.Workers.AsNoTracking().Where(w => w.WorkplaceId == cheker.Id).ToList();
                return worker;
                
                
                
            }
        }
        public void AddRate(string workername, int rate)
        {
            using (WorkersDb db = new WorkersDb())
            {
                var worker = db.Workers.FirstOrDefault(w => w.Name == workername);

                if (worker == null)
                {
                    Console.WriteLine("Работник не найден");
                    return;
                }

                var newRate = new Rate
                {
                    RateOfWork = rate,
                    WorkerId = worker.Id
                };

                db.Rates.Add(newRate);
                db.SaveChanges();
            }
        }
        public void UpdateWorker<T>(int workerId,int typeOfOperation,T information)
        {
            using(WorkersDb db = new WorkersDb())
            {
                //Возможные операции
                switch (typeOfOperation)
                {
                    //Изменить имя
                    case 1:
                        if (information is string newName)
                        {
                            var worker = db.Workers.FirstOrDefault(w => w.Id == workerId);
                            if (worker != null)
                            {
                                worker.Name = newName;
                                db.SaveChanges();
                            }
                        }
                        break;
                    //Изменить возраст
                    case 2:
                        if(information is int newAge)
                        {
                            var worker = db.Workers.FirstOrDefault(w => w.Id==workerId);
                            if(worker != null)
                            {
                                if(newAge > 0)
                                {
                                    worker.Age = newAge;
                                    db.SaveChanges();
                                }
                                else
                                {
                                    MessageBox.Show(
                           "Возраст должен быть больше 0!",
                           "Ошибка валидации",
                           MessageBoxButton.OK,
                           MessageBoxImage.Error

                          ); ;
                                    return;
                                }
                                
                            }
                        }
                        break;
                    //Изменить описание
                    case 3:
                        if (information is string newDes)
                        {
                            var worker = db.Workers.FirstOrDefault(w => w.Id == workerId);
                            if (worker != null)
                            {
                                worker.Description = newDes;
                                db.SaveChanges();
                            }
                        }
                        break;
                    //Изменить тип работы
                    case 4:
                        if (information is string newType)
                        {
                            var worker = db.Workers.FirstOrDefault(w => w.Id == workerId);
                            if (worker != null)
                            {
                                worker.TypeOfWork = newType;
                                db.SaveChanges();
                            }
                        }
                        break;

                }
            }
        }
        public void DeleteRate(string workername, int rate) {
            using (WorkersDb db = new WorkersDb())
            {
                var worker = db.Workers.Where(w => w.Name == workername).FirstOrDefault();
                var Rate = db.Rates.Where(r => r.WorkerId == worker.Id).FirstOrDefault();
                db.Rates.Where(r => r.RateOfWork == rate);

            }
        }

    }
}
