using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace TermProject.Models
{
    public class WinterContext : DbContext
    {
        public WinterContext(DbContextOptions<WinterContext> options) : base(options) 
        { }
        public DbSet<SportsActivities> Events { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SportsActivities>().HasData(
                
                new SportsActivities
                {
                    Id = 1,
                    SportActivity = "Skiing",
                    EquipmentType = "Skis, Helmut, Poles",
                    EquipmentAmount = 1000.00,
                    NumberOfPlayers = 1
                },

                new SportsActivities
                {
                    Id = 2,
                    SportActivity = "Hockey",
                    EquipmentType = "Helmut, gloves, pads, stick, skates",
                    EquipmentAmount = 2500.00,
                    NumberOfPlayers = 12,
                    Organizations = "NHL",
                    PracticeTime = 60,
                },

                new SportsActivities
                {
                    Id = 3,
                    SportActivity = "Football",
                    EquipmentType = "Helmut, pads, cleates, Uniforms",
                    EquipmentAmount = 700.00,
                    NumberOfPlayers = 50,
                    NumberOfTeams = 32
                }
                    );
        }
    
    }
}
