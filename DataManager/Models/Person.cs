using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DataManager.Models
{
    /// <summary>
    /// Represents one specific person.
    /// </summary>
    public class Person
    {
        /// <summary>
        /// ID 
        /// </summary>
        public int Id { get; set; } = 0;
        /// <summary>
        /// First Name
        /// </summary>
        public string FirstName { get; set; } = "";
        /// <summary>
        /// Last Name
        /// </summary>
        public string LastName { get; set; } = "";
    }
}