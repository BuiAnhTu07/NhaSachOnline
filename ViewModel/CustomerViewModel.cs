using System;

namespace NhaSachOnline.ViewModel
{
    public class CustomerViewModel
    {
        public int Id { get; set; }

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public DateTime? RegisterDate { get; set; }
    }
}