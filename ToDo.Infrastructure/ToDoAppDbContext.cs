using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Todo.Infrastructure.Persistence.Entities;
using ToDo.Infrastructure.Persistance.Entity;

namespace ToDo.Infrastructure
{
    public class ToDoAppDbContext:DbContext
    {
        public ToDoAppDbContext(DbContextOptions<ToDoAppDbContext> options):base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<TodoList> TodoLists { get; set; }
        public DbSet<TodoItem> TodoItems { get; set; } 
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TodoItemTag> TodoItemTags { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Comments reach Users through two paths (directly, and via TodoItem -> TodoList -> User).
            // SQL Server rejects multiple cascade paths, so this direct one must not cascade.
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
