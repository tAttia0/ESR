using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;
using System.Xml.Serialization;

namespace ESR.BOL.AccountModels
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {        
        public bool AppAdmin { get; set; }

        [NotMapped]
        public bool Disabled
        {
            get => LockoutEndDateUtc.HasValue;
            set
            {
                if (value)
                    LockoutEndDateUtc = DateTime.Today.AddYears(100);
                else
                    LockoutEndDateUtc = null;
            }
        }

        [XmlIgnore]
        [ForeignKey(nameof(Id))]
        public virtual ICollection<UserScreen> UserScreens { get; set; }

        [XmlIgnore]
        [ForeignKey(nameof(Id))]
        public virtual ICollection<UserBranch> UserBranchs { get; set; }

        [JsonIgnore]
        public override int AccessFailedCount { get => base.AccessFailedCount; set => base.AccessFailedCount = value; }

        [JsonIgnore]
        public override ICollection<IdentityUserClaim> Claims => base.Claims;

        [JsonIgnore]
        public override bool EmailConfirmed { get => base.EmailConfirmed; set => base.EmailConfirmed = value; }

        [JsonIgnore]
        public override ICollection<IdentityUserLogin> Logins => base.Logins;

        [JsonIgnore]
        public override bool LockoutEnabled { get => base.LockoutEnabled; set => base.LockoutEnabled = value; }

        [JsonIgnore]
        public override DateTime? LockoutEndDateUtc { get => base.LockoutEndDateUtc; set => base.LockoutEndDateUtc = value; }

        [JsonIgnore]
        public override string PasswordHash { get => base.PasswordHash; set => base.PasswordHash = value; }

        [JsonIgnore]
        public override string PhoneNumber { get => base.PhoneNumber; set => base.PhoneNumber = value; }

        [JsonIgnore]
        public override bool PhoneNumberConfirmed { get => base.PhoneNumberConfirmed; set => base.PhoneNumberConfirmed = value; }

        [JsonIgnore]
        public override bool TwoFactorEnabled { get => base.TwoFactorEnabled; set => base.TwoFactorEnabled = value; }

        [JsonIgnore]
        public override string SecurityStamp { get => base.SecurityStamp; set => base.SecurityStamp = value; }

        [JsonIgnore]
        public override ICollection<IdentityUserRole> Roles => base.Roles;

        public ClaimsIdentity GenerateUserIdentity(UserManager<ApplicationUser> manager, string authenticationType)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = manager.CreateIdentity(this, authenticationType);

            // Add custom user claims here
            return userIdentity;
        }
    }
}
