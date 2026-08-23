using System;
using System.Collections.Generic;
using System.Text;

namespace WorkersApp.ORM

{

    public class DashboardStats
    {
        public int TotalWorkplaces { get; set; }     
        public int TotalWorkers { get; set; }        
        public int TotalJobTypes { get; set; }       
        public int NewWorkersCount { get; set; }     
    } 



    public class Worker
    {
        public int Id {  get; set; }

        public string Name { get; set; } 

        public int Age { get; set; }

        public string? Description { get; set; }


        public string? StatusOfUseful { get; set; }

        public string TypeOfWork { get; set; }

        public List<Rate> Rates { get; set; }

        public int WorkplaceId{  get; set; }

        public Workplace? Workplace { get; set; }
    }

    public class Rate
    {
        public int Id { get; set; }

        public int RateOfWork {  get; set; }

        public int WorkerId { get; set; }

        public Worker? Worker { get; set; }
    }
    public class Workplace
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<Worker> WorkerList { get; set; }
    }
}


