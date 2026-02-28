using BookProject.EntityFrameworkCore;

namespace BookProject.Tests.TestDatas
{
    public class TestDataBuilder
    {
        private readonly BookProjectDbContext _context;

        public TestDataBuilder(BookProjectDbContext context)
        {
            _context = context;
        }

        public void Build()
        {
            //create test data here...
        }
    }
}