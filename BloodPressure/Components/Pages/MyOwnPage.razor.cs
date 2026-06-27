using BloodPressure.Infrastructure.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace BloodPressure.Components.Pages
{
    public partial class MyOwnPage
    {
        [Inject] public required BloodPressureContext BPContext { get; set; }


        public async Task ButtonClick()
        {

            var users =  await BPContext.Users.ToListAsync();

            if (users.Any())

            {
                foreach (var user in users)
                {
                    
                }
            }


        }


    }
}
