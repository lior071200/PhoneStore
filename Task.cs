using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStore.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class TaskManagementDBContext : DbContext
    {
        public TaskManagementDBContext() : base("name=TaskManagementDB") { }
        public DbSet<Task> Tasks { get; set; }
    }
}