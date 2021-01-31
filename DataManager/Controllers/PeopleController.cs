using DataManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace DataManager.Controllers
{
    public class PeopleController : ApiController
    {
        // GET: api/People
        List<Person> people = new List<Person>();

        /// <summary>
        /// Constructor with FirstName, LastName, Id.
        /// Initialize dummy data with 3 records.
        /// </summary>
        public PeopleController() {
            // Data Access layer can be here.
            people.Add(new Person { FirstName = "John", LastName = "Doe", Id = 1 });
            people.Add(new Person { FirstName = "Donald", LastName = "Duck", Id = 2 });
            people.Add(new Person { FirstName = "Anthony", LastName = "Fauci", Id = 3 });
        }

        /// <summary>
        /// People/GetFirstNames
        /// </summary>
        /// <returns>List of First Names</returns>
        //[Route("api/People/GetFirstNames/{userId:int}/{age:int}")] // instead of creating a new controller, customize this controller to load as below!
        [Route("api/People/GetFirstNames")] // instead of creating a new controller, customize this controller to load as below!
        [HttpGet] // specific the type of protocol, GET request. Default is GET.
        //public List<string> GetFirstNames(int userId, int age)
        public List<string> GetFirstNames()
        {
            return people.Select(x => x.FirstName).ToList();
        }
            
        public List<Person> Get()
        {
            return people;
        }

        // GET: api/People/5
        public Person Get(int id)
        {
            // Data Access stuff is great, but how do i put that into whateever User interface the product uses!
            // Database calls should not happen in API or any User interface, it should happen in the class library, so at API level 
            // it does not matter what the database is or how you are talking to it you would just doing calls like this - pass a list of people or pass a people with specific id.
            // API layer hides the business logic and data access, and so not direct access to db, only via API.
            // Reason : This controller can be reused for different data access methods.
            return people.Where(x => x.Id == id).FirstOrDefault();
        }

        // POST: api/People
        public void Post(Person value)
        {
            people.Add(value);
        }

        // DELETE: api/People/5
        public void Delete(int id)
        {
        }
    }
}
