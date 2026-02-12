using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.DTOs.Requests
{
    public class PageRequest<T> where T : class
    {
        public int PageIndex { get; set; } = 0;
        public int PageSize { get; set; }
        public T? Filter { get; set; }
    }
}
