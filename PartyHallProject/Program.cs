using System;
using System.Collections;
using System.IO;

using PartyHallProject.Entities;
using PartyHallProject.Logic;

namespace PartyHallProject;

public sealed class Program
{
    public static void Main(string[] args)
    {
        try
        {
            //init load
            var myHall = new PartyHall("moon");
            var systemLogic = new SystemLogic(myHall);

            try
            {
                myHall.Add<Employee>(new Employee("mercury", "littlePlanet", "12345678", "1", 1000, "waiter"));
                myHall.Add<Employee>(new Employee("venus", "hotPlanet", "23456789", "2", 1000, "waiter"));
                myHall.Add<Employee>(new Employee("earth", "planet", "34567890", "3", 1000, "cook"));
                myHall.Add<Employee>(new Employee("mars", "planet", "45678901", "4", 1000, "cook"));
                myHall.Add<Employee>(new Employee("jupiter", "bigPlanet", "56789012", "5", 1000, "clown"));
                myHall.Add<Employee>(new Employee("saturn", "bigPlanet", "56789012", "6", 1000, "dj"));
                myHall.Add<Organizer>(new Organizer("uranus", "coldPlanet", "56789012", "7", 1000, "organizer", 250));
                myHall.Add<Organizer>(new Organizer("neptune", "coldPlanet", "56789012", "8", 1000, "organizer", 250));

                myHall.Add<Event>(new Event("np-000", "non-party", new Customer("iapetus", "satellite", "33333333", "iapetus@gmail.com"), DateTime.Today));
                myHall.Add<Event>(new Event("pp-000", "party", new Customer("charon", "satellite", "22222222", "charon@gmail.com"), DateTime.Today.AddDays(1)));
                myHall.Add<Event>(new Event("yp-000", "yes-party", new Customer("moon", "satellite", "11111111", "moon@gmail.com"), DateTime.Today.AddDays(2)));


                myHall.Add<Service>(new Service("inflatable castles", "medium size inflatable castle for children", 50));
                myHall.Add<Service>(new Service("trampoline", "trampoline for 3 peoples max", 50));
                myHall.Add<Service>(new Service("chocolate fountain", "three-tiered chocolate fountain", 100));
                myHall.Add<Service>(new Service("dj", "a disk jokey for the party", 50));
                myHall.Add<Service>(new Service("musician band", "chosen musician band playing", 500));
                myHall.Add<Service>(new Service("singer", "chosen singer singing", 80));
                myHall.Add<Service>(new Service("non-alcoholic drinks", "varieties of non-alcoholic drinks", 200));
                myHall.Add<Service>(new Service("alcoholic drinks", "varieties of alcoholic drinks", 300));
                myHall.Add<Service>(new Service("party costumes", "some costumes for any special party, all sizes", 100));
            }
            catch (ArgumentException argumentException)
            {
                Console.Write("Argument exception in the init load:  ");
                Console.WriteLine(argumentException.Message);
                Console.Write(">> ");
                Console.ReadLine();
                return;
            }
            catch (Exception)
            {
                Console.WriteLine("There was an error in the init load.");
                Console.Write(">> ");
                Console.ReadLine();
                return;
            }
            
            
            int option;
            do
            {
                //console init
                Console.WriteLine("Welcome to console party hall manager.");
                Console.WriteLine("Next, choose any option.\n");
                //menu
                Console.WriteLine("1- Add a service to an event");
                Console.WriteLine("2- Delete a service from an event");
                Console.WriteLine("3- Hire an employee");
                Console.WriteLine("4- Fire an employee");
                Console.WriteLine("5- Reserve hall for a new event");
                Console.WriteLine("6- Cancel an event");
                Console.WriteLine("7- Submenu");
                Console.WriteLine("8- Exit");
                Console.Write(">> ");
                
                var next = int.TryParse(Console.ReadLine(), out option);
                Console.Clear();
                
                if (!next)
                {
                   Console.WriteLine("Invalid option. You must enter an integer number.");
                   Console.WriteLine("Please, press enter to try again.");
                   Console.Write(">> ");
                   Console.ReadLine();
                   Console.Clear();
                   continue;
                }

                bool inputError;
                switch (option)
                {
                    //add service
                    case 1:
                    {
                        do
                        {
                            inputError = false;
                            
                            Console.WriteLine("Please, enter the ID of the event you want to add a service.");
                            Console.Write(">> ");
                            
                            var eventId = Console.ReadLine();
                            Console.Clear();
                            
                            if (string.IsNullOrEmpty(eventId))
                            {
                                Console.WriteLine("Invalid input. Please, be careful of entry a non-empty value.");
                                Console.WriteLine("Press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }
                            
                            if (!myHall.Exist<Event>(eventId))
                            {
                                Console.WriteLine("Invalid event ID. The event does not exist.");
                                Console.WriteLine("Do you want to try again? [Y/N].");
                                Console.Write(">> ");
                                
                                var tryAnotherId = Console.ReadLine()?.Trim().ToUpper();
                                Console.Clear();
                                
                                while (tryAnotherId == null || tryAnotherId != "Y" && tryAnotherId != "N")
                                {
                                    Console.WriteLine("Invalid option. You must enter Y or N.");
                                    Console.Write(">> ");
                                    tryAnotherId = Console.ReadLine()?.Trim().ToUpper();
                                    Console.Clear();
                                }

                                if (tryAnotherId == "Y")
                                {
                                    inputError = true;
                                    continue;
                                }
                                if (tryAnotherId == "N")
                                    break;
                            }
                            
                            var anEvent = myHall.Get<Event>(eventId);
                            
                            do
                            {
                                inputError = false;
                                
                                Console.WriteLine($"Adding service to event {eventId}.");
                                Console.WriteLine("List of services available:\n");
                                systemLogic.ListingServices();
                                Console.WriteLine("\nEnter the name of the service you want to add or 'q' to quit.");
                                Console.Write(">> ");
                                
                                var serviceName = Console.ReadLine();
                                
                                while (string.IsNullOrEmpty(serviceName) || serviceName != "q" && !myHall.Exist<Service>(serviceName))
                                {
                                    Console.WriteLine("\nInvalid service name.");
                                    Console.WriteLine("Try another one.");
                                    Console.Write(">> ");
                                    serviceName = Console.ReadLine();
                                }
                                
                                if (serviceName == "q")
                                {
                                    Console.Clear();
                                    break;
                                }
                                
                                Console.WriteLine("\nHow many services of the type do you want to add?");
                                Console.Write(">> ");
                                
                                int quantity;
                                var isQuantity = int.TryParse(Console.ReadLine(), out quantity);

                                while (!isQuantity || quantity <= 0)
                                {
                                    Console.WriteLine("\nInvalid option. You must enter an integer number greater than 0.");
                                    Console.WriteLine("Try again.");
                                    Console.Write(">> ");
                                    isQuantity = int.TryParse(Console.ReadLine(), out quantity);
                                }
                                Console.Clear();

                                if (systemLogic.AddService(eventId, serviceName, quantity))
                                    Console.WriteLine("Service added successfully.");
                                else
                                    Console.WriteLine("There was an error in the service addition.");
                                Console.WriteLine("Press Enter to continue...");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                
                            } while (inputError);

                        } while (inputError);
                        break;
                    }
                    //delete service
                    case 2:
                    {
                        do
                        {
                            inputError = false;
                            
                            Console.WriteLine("Please, enter the ID of the event you want to quit a service.");
                            Console.Write(">> ");
                            
                            var eventId = Console.ReadLine();
                            Console.Clear();
                            
                            if (string.IsNullOrEmpty(eventId))
                            {
                                Console.WriteLine("Please, be careful of entry a non-empty value.");
                                Console.WriteLine("Press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }
                            
                            if (!myHall.Exist<Event>(eventId))
                            {
                                Console.WriteLine("Invalid event ID. The event does not exist.");
                                Console.WriteLine("Do you want to try again? [Y/N].");
                                Console.Write(">> ");
                                
                                var tryAnotherId = Console.ReadLine()?.Trim().ToUpper();
                                Console.Clear();
                                
                                while (tryAnotherId == null || tryAnotherId != "Y" && tryAnotherId != "N")
                                {
                                    Console.WriteLine("Invalid option. You must enter Y or N.");
                                    Console.Write(">> ");
                                    tryAnotherId = Console.ReadLine()?.Trim().ToUpper();
                                }

                                if (tryAnotherId == "Y")
                                {
                                    inputError = true;
                                    continue;
                                }
                                if (tryAnotherId == "N")
                                    break;
                            }
                            
                            do
                            {
                                inputError = false;

                                Console.WriteLine($"Deleting service to event {eventId}.");
                                Console.WriteLine("Enter the name of the service you want to quit.");
                                Console.Write(">> ");
                                
                                var serviceName = Console.ReadLine();
                                Console.Clear();

                                if (string.IsNullOrEmpty(serviceName))
                                {
                                    Console.WriteLine("Invalid input. You cannot enter an empty name.");
                                    Console.WriteLine("Press Enter to try again...");
                                    Console.Write(">> ");
                                    Console.ReadLine();
                                    Console.Clear();
                                    inputError = true;
                                    continue;
                                }

                                if (!systemLogic.DeleteService(eventId, serviceName))
                                {
                                    if (!myHall.Exist<Service>(serviceName))
                                        Console.WriteLine("Invalid service name. The service does not exist.");
                                    else
                                        Console.WriteLine($"Invalid service name. The service does not belong to the event {eventId}.");
                                    
                                    Console.WriteLine("Do you want to try again? [Y/N].");
                                    Console.Write(">> ");
                                    var tryAnotherName = Console.ReadLine()?.Trim().ToUpper();
                                    Console.Clear();
                                    
                                    while (tryAnotherName == null || tryAnotherName != "N" && tryAnotherName != "Y")
                                    {
                                        Console.WriteLine("Invalid option. You must enter Y or N.");
                                        Console.Write(">> ");
                                        tryAnotherName = Console.ReadLine()?.Trim().ToUpper();
                                        Console.Clear();
                                    }

                                    if (tryAnotherName == "Y")
                                    {
                                        inputError = true;
                                        continue;
                                    }
                                    if (tryAnotherName == "N")
                                        break;
                                }
                                
                                Console.WriteLine("Service deleted successfully.");
                                Console.WriteLine("Press Enter to continue...");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                
                            } while (inputError);
                        } while (inputError);
                        
                        break;
                    }
                    //hire employee
                    case 3:
                    {
                        do
                        {
                            inputError = false;
                            
                            Console.WriteLine("Next, enter required data about the new employee.\n");
                            Console.WriteLine("Dni");
                            Console.Write(">> ");
                            
                            var dni = Console.ReadLine();
                            
                            if (string.IsNullOrEmpty(dni) || dni.Length != 8 || !int.TryParse(dni, out _))
                            {
                                Console.Clear();
                                Console.WriteLine("Invalid dni value.");
                                Console.WriteLine("Please, press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }
                            
                            Console.WriteLine("First name");
                            Console.Write(">> ");
                            
                            var firstname = Console.ReadLine();
                            
                            Console.WriteLine("Last name");
                            Console.Write(">> ");
                            
                            var lastName = Console.ReadLine();
                            
                            if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastName))
                            {
                                Console.Clear();
                                Console.WriteLine("Invalid input. You cannot enter an empty value for first or lastname.");
                                Console.WriteLine("Press Enter to try again...");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }
                            
                            Console.WriteLine("Docket");
                            Console.Write(">> ");

                            var docket = Console.ReadLine();
                            
                            if (string.IsNullOrEmpty(docket))
                            {
                                Console.Clear();
                                Console.WriteLine("Invalid docket value. You must enter a non-empty value for docket.");
                                Console.WriteLine("Please, press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }
                            
                            Console.WriteLine("Salary");
                            Console.Write(">> ");
                            
                            double salary;
                            var isSalary = double.TryParse(Console.ReadLine(), out salary);
                            
                            if (!isSalary || salary <= 0)
                            {
                                Console.Clear();
                                Console.WriteLine("Invalid salary value.");
                                Console.WriteLine("Please, press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }
                            
                            Console.WriteLine("Position or description about its role.");
                            Console.Write(">> ");
                            
                            var job = Console.ReadLine()?.Trim().ToLower();
                            
                            if (string.IsNullOrEmpty(job))
                            {
                                Console.Clear();
                                Console.WriteLine("Invalid input. You cannot enter an empty value for the employees's position.");
                                Console.WriteLine("Press Enter to try again...");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }
                            
                            Console.Clear();
                            Console.WriteLine("Will be the employee an organizer? [Y/N]");
                            Console.Write(">> ");
                            
                            var isOrganizer = Console.ReadLine()?.Trim().ToUpper();
                            
                            while (string.IsNullOrEmpty(isOrganizer) || isOrganizer != "N" && isOrganizer != "Y")
                            {
                                Console.WriteLine("Invalid option.");
                                Console.WriteLine("Please, enter Y or N.");
                                Console.Write(">> ");
                                isOrganizer = Console.ReadLine()?.Trim().ToUpper();
                                Console.Clear();
                            }

                            var employeeHired = false;
                            
                            if (isOrganizer == "N") 
                                employeeHired = systemLogic.HireEmployee(new Employee(firstname, lastName, dni, docket, salary, job));
                            
                            while (isOrganizer == "Y")
                            {
                                isOrganizer = null;
                                
                                Console.WriteLine("salary bonus");
                                Console.Write(">> ");
                                double bonus;
                                var isBonus = double.TryParse(Console.ReadLine(), out bonus);
                                
                                if (!isBonus || bonus <= 0)
                                {
                                    Console.Clear();
                                    Console.WriteLine("Invalid bonus value.");
                                    Console.WriteLine("Please, press enter to try again.");
                                    Console.Write(">> ");
                                    Console.ReadLine();
                                    Console.Clear();
                                    isOrganizer = "Y";
                                    continue;
                                }
                                employeeHired = systemLogic.HireEmployee(new Organizer(firstname, lastName, dni, docket, salary, job, bonus));
                            }

                            Console.Clear();
                            if (!employeeHired)
                            {
                                Console.WriteLine("The employee could not be hired.");
                                Console.WriteLine("The employee is already hired or you used a docket that belongs to another employee.");
                            }
                            else
                                Console.WriteLine("The employee was hired successfully.");
                            Console.WriteLine("Press Enter to continue...");
                            Console.Write(">> ");
                            Console.ReadLine();
                            Console.Clear();
                            
                        } while (inputError);
                        
                        break;
                    }
                    //fire employee
                    case 4:
                    {
                        Employee? deletedEmployee = null;
                        do
                        {
                            inputError = false;
                            
                            Console.WriteLine("Enter docket of the employee you want to fire.");
                            Console.Write(">> ");
                            
                            var employeeDocket = Console.ReadLine();
                            Console.Clear();
                            
                            if (string.IsNullOrEmpty(employeeDocket))
                            {
                                Console.Clear();
                                Console.WriteLine("Please, be careful of entry a non-empty value.");
                                Console.WriteLine("Press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }

                            deletedEmployee = myHall.Get<Employee>(employeeDocket);
                            
                            if (!systemLogic.DismissEmployee(employeeDocket))
                            {
                                Console.WriteLine("Invalid employee docket. The docket does not belong to any employee.");
                                Console.WriteLine("Do you want to try again? [Y/N].");
                                Console.Write(">> ");
                                
                                var tryAnotherId = Console.ReadLine()?.Trim().ToUpper();
                                Console.Clear();
                                
                                while (tryAnotherId != "N" && tryAnotherId != "Y")
                                {
                                    Console.WriteLine("Invalid option.");
                                    Console.WriteLine("Please, enter Y or N.");
                                    Console.Write(">> ");
                                    tryAnotherId = Console.ReadLine()?.Trim().ToUpper();
                                    Console.Clear();
                                }

                                if (tryAnotherId == "N")
                                    break;
                                inputError = true;
                                continue;
                            }
                            
                            Console.WriteLine("The employee was fired successfully.");
                            Console.WriteLine("Press Enter to continue...");
                            Console.Write(">> ");
                            Console.ReadLine();
                            Console.Clear();
                            
                            inputError = false;
                            
                        } while (inputError);

                        if (deletedEmployee is Organizer)
                        {
                            var eventsWithoutOrganizer = myHall.OrganizerEvents(deletedEmployee.Docket);
                            if (eventsWithoutOrganizer.Count > 0)
                            {
                                Console.Write("events without organizer: ");
                                foreach(var index in eventsWithoutOrganizer)
                                {
                                    if(index == eventsWithoutOrganizer[^1])
                                        Console.Write($"{index}\n");
                                    Console.Write($"{index}, ");
                                }

                                Console.ReadLine();
                                Console.Clear();
                            }
                        }
                        break;
                    }
                    //reserve hall
                    case 5:
                    {
                        do
                        {
                            inputError = false;
                            
                            /*date entry*/
                            
                            Console.WriteLine("Enter the date on which client wishes to book the hall [YYYY/MM/DD].");
                            Console.Write(">> ");

                            DateTime bookDate;
                            
                            var isDate = DateTime.TryParse(Console.ReadLine(), out bookDate);
                            Console.Clear();
                            
                            if (!isDate)
                            {
                                Console.WriteLine("invalid date format. Please, be careful to enter a valid date.");
                                Console.WriteLine("Press enter to try again...");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }

                            if (myHall.DateOccupied(bookDate))
                            {
                                Console.WriteLine("The date entered is already occupied.");
                                Console.WriteLine("Try another date? [Y/N].");
                                Console.Write(">> ");
                                var tryAgain = Console.ReadLine()?.Trim().ToUpper();
                                Console.Clear();

                                while (tryAgain == null || tryAgain != "Y" && tryAgain != "N")
                                { 
                                    Console.WriteLine("Invalid option. You must enter Y or N.");
                                    Console.Write(">> ");
                                    tryAgain = Console.ReadLine()?.Trim().ToUpper();
                                    Console.Clear();
                                }

                                if (tryAgain == "N")
                                    break;
                                inputError = true;
                                continue;
                            }
                            
                            Console.WriteLine("The date is free. Press enter to continue...");
                            Console.Write(">> ");
                            Console.ReadLine();
                            Console.Clear();
                            
                            /*customer entry*/
                            Customer? newCustomer = null;
                            do
                            {
                                inputError = false; 
                                
                                Console.WriteLine("Enter the customer's first name");
                                Console.Write(">> ");
                                var firstName = Console.ReadLine();
                                
                                Console.WriteLine("Enter the customer's last name");
                                Console.Write(">> ");
                                var lastName = Console.ReadLine();
                                
                                Console.WriteLine("Enter the customer's dni");
                                Console.Write(">> ");
                                
                                var dni = Console.ReadLine();
                                
                                Console.WriteLine("Enter the customer's contact data");
                                Console.Write(">> ");
                                var contact = Console.ReadLine();
                                Console.Clear();
                                
                                if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(dni) 
                                    || dni.Length != 8 || !int.TryParse(dni, out _) || string.IsNullOrEmpty(contact))
                                {
                                    if(string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                                        Console.WriteLine("Invalid input for names data.");
                                    if(string.IsNullOrEmpty(dni) || dni.Length != 8 || !int.TryParse(dni, out _))
                                        Console.WriteLine("Invalid dni value.");
                                    if(string.IsNullOrEmpty(contact))
                                        Console.WriteLine("Invalid contact data.");
                                    
                                    Console.WriteLine("Press Enter to try customer data again...");
                                    Console.Write(">> ");
                                    Console.ReadLine();
                                    Console.Clear();
                                    inputError = true;
                                    continue;
                                }
                                
                                newCustomer = new Customer(firstName, lastName, dni, contact);
                                if(newCustomer == null) throw new Exception("Invalid customer object.");
                                
                                Console.WriteLine("Customer's data entered successfully.");
                                Console.WriteLine("Press Enter to continue...");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                
                            } while(inputError);
                            
                            /*event data entry*/
                            Event? newEvent = null;
                            do
                            {
                                inputError = false;
                                
                                Console.WriteLine("ID for the new event");
                                Console.Write(">> ");
                                var idEvent = Console.ReadLine();
                                
                                Console.WriteLine("Enter a description about the event (type of event for example).");
                                Console.Write(">> ");
                                var description = Console.ReadLine();
                                Console.Clear();
                                
                                if (string.IsNullOrEmpty(idEvent) || myHall.Exist<Event>(idEvent) || string.IsNullOrEmpty(description))
                                {
                                    Console.WriteLine("Invalid customer data provided (check empty fields or DNI length).");
                                    Console.WriteLine("Press Enter to try again...");
                                    Console.Write(">> ");
                                    Console.ReadLine();
                                    Console.Clear();
                                    inputError = true;
                                    continue;
                                }
                                
                                newEvent = new Event(idEvent, description, newCustomer, bookDate);

                                Console.WriteLine("Customer data entered successfully.");
                                Console.WriteLine("Press Enter to continue...");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                
                            } while (inputError);
                            
                            /*service entry*/
                            
                            Console.WriteLine("Do yo want to add any service to the event? [Y/N]");
                            Console.Write(">> ");

                            var addEvent = Console.ReadLine()?.Trim().ToUpper();
                            Console.Clear();

                            while (string.IsNullOrEmpty(addEvent) || addEvent != "Y" && addEvent != "N")
                            {
                                Console.WriteLine("Invalid option. You must enter Y or N.");
                                Console.Write(">> ");
                                addEvent = Console.ReadLine()?.Trim().ToUpper();
                                Console.Clear();
                            }

                            while (addEvent == "Y")
                            {
                                addEvent = null;
                                
                                Console.WriteLine("List of services available:\n");
                                systemLogic.ListingServices();
                                Console.WriteLine("\nEnter the name of the service you want to add or 'q' to quit");
                                Console.Write(">> ");
                                
                                var serviceName = Console.ReadLine()?.Trim().ToLower();
                                
                                while (string.IsNullOrEmpty(serviceName) || serviceName != "q" && !myHall.Exist<Service>(serviceName))
                                {
                                    Console.WriteLine("\nInvalid service name.");
                                    Console.WriteLine("Try another one.");
                                    Console.Write(">> ");
                                    serviceName = Console.ReadLine()?.Trim().ToLower();
                                }
                                
                                if (serviceName == "q")
                                {
                                    Console.Clear();
                                    break;
                                }

                                
                                Console.WriteLine("\nHow many services of the type do you want to add?");
                                Console.Write(">> ");
                                int quantity;
                                
                                var isQuantity = int.TryParse(Console.ReadLine(), out quantity);

                                while (!isQuantity || quantity <= 0)
                                {
                                    Console.WriteLine("\nInvalid option. You must enter an integer number greater than 0.");
                                    Console.WriteLine("Try again.");
                                    Console.Write(">> ");
                                    isQuantity = int.TryParse(Console.ReadLine(), out quantity);
                                }
                                Console.Clear();

                                if (systemLogic.AddService(newEvent.Id, serviceName, quantity))
                                    Console.WriteLine("Service added successfully.");
                                else
                                    Console.WriteLine("There was an error in the service addition.");
                                
                                Console.WriteLine("\nIf you want to add another service, enter Y.");
                                Console.Write(">> ");
                                
                                addEvent = Console.ReadLine()?.Trim().ToUpper();
                                Console.Clear();
                            }
                            
                            /*organizer data entry*/
                            
                            Console.WriteLine("Finally, you must assigned a organizer to the event.");
                            Console.WriteLine("List of organizers:\n");
                            systemLogic.ListingOrganizers();
                            Console.WriteLine("\nEnter the docket of the organizer you want to assign.");
                            Console.Write(">> ");

                            var organizerDocket = Console.ReadLine();

                            while (string.IsNullOrEmpty(organizerDocket) || myHall.Get<Employee>(organizerDocket) is not Organizer)
                            {
                                Console.WriteLine("\nInvalid organizer docket.");
                                Console.WriteLine("Try another one.");
                                Console.Write(">> ");
                                organizerDocket = Console.ReadLine()?.Trim().ToUpper();
                            }
                            Console.Clear();
                            
                            var chosenOrganizer = myHall.Get<Employee>(organizerDocket);
                            if(chosenOrganizer is not Organizer) throw new Exception("Invalid organizer object.");
                            
                            newEvent?.AddOrganizer((Organizer)chosenOrganizer);
                                
                            Console.WriteLine("The organizer was assigned successfully.");
                            Console.WriteLine("...");

                            systemLogic.ReserveHall(newEvent);
                            
                            Console.WriteLine("The reservation was made successfully.");
                            Console.WriteLine("Press Enter to continue...");
                            Console.Write(">> ");
                            Console.ReadLine();
                            Console.Clear();
                            
                        } while (inputError);
                        
                        break;
                    }
                    //cancel event
                    case 6:
                    {
                        do
                        {
                            inputError = false;

                            Console.WriteLine("Id of the event you want to cancel.");
                            Console.Write(">> ");

                            var eventId = Console.ReadLine();
                            Console.Clear();

                            if (string.IsNullOrEmpty(eventId))
                            {
                                Console.WriteLine("Please, be careful of entry a non-empty value for event id.");
                                Console.WriteLine("Press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                inputError = true;
                                continue;
                            }

                            var less30Days = myHall.Get<Event>(eventId)?.CloserThan30();
                            
                            if (!systemLogic.CancelEvent(eventId))
                            {
                                Console.WriteLine("Invalid event ID. The event does not exist.");
                                Console.WriteLine("Do you want to try again? [Y/N].");
                                Console.Write(">> ");
                                
                                var tryAnotherId = Console.ReadLine()?.Trim().ToUpper();

                                while (tryAnotherId == null || tryAnotherId != "Y" && tryAnotherId != "N")
                                {
                                    Console.WriteLine("\nInvalid option. You must enter Y or N.");
                                    Console.Write(">> ");
                                    tryAnotherId = Console.ReadLine()?.Trim().ToUpper();
                                } 
                                
                                Console.Clear();
                                
                                if (tryAnotherId == "N")
                                    break;
                                inputError = true;
                                continue;
                            }
                            
                            Console.WriteLine("The event was canceled successfully.\n");

                            if (less30Days != null && (bool)less30Days)
                            {
                                Console.WriteLine("The event date was less than 30 days away.");
                                Console.WriteLine("The client will have to pay for the entire service.");
                            }
                            else
                            {
                                Console.WriteLine("The event date was more than 30 days away.");
                                Console.WriteLine("The deposit is not refunded.");
                            }
                            
                            Console.WriteLine("\nPress Enter to continue...");
                            Console.Write(">> ");
                            Console.ReadLine();
                            Console.Clear();
                        } while (inputError);
                        break;
                    }
                    //Print submenu: list of events, clients, employees and list of events for a specific month.
                    case 7:
                    {
                        int subOption;
                        do
                        {
                            Console.WriteLine("Submenu for print special data.\n");
                            Console.WriteLine("1- List of events");
                            Console.WriteLine("2- List of clients");
                            Console.WriteLine("3- List of employees");
                            Console.WriteLine("4- List of events for a specific month");
                            Console.WriteLine("5- Back");
                            Console.Write(">> ");
                            
                            var isNumber = int.TryParse(Console.ReadLine(), out subOption);
                            Console.Clear();
                            
                            if (!isNumber)
                            {
                                Console.WriteLine("Invalid option. You must enter an integer number.");
                                Console.WriteLine("Please, press enter to try again.");
                                Console.Write(">> ");
                                Console.ReadLine();
                                Console.Clear();
                                continue;
                            }

                            if (subOption == 5) 
                                break;
                            
                            switch (subOption)
                            {
                                case 1:
                                {
                                    systemLogic.PrintEvents();
                                    break;
                                }
                                case 2:
                                {
                                    systemLogic.PrintCustomers();
                                    break;
                                }
                                case 3:
                                {
                                    systemLogic.PrintEmployees();
                                    break;
                                }
                                case 4:
                                {
                                    bool validMonth;
                                    do
                                    {
                                        Console.WriteLine("Please, enter a number month (1-12): ");
                                        Console.Write(">> ");

                                        int month;
                                        validMonth = int.TryParse(Console.ReadLine(), out month);
                                        Console.Clear();

                                        if (!validMonth)
                                        {
                                            Console.WriteLine("Invalid option. You must enter a number.");
                                            Console.WriteLine("Press enter to try again.");
                                            Console.Write(">> ");
                                            Console.ReadLine();
                                            Console.Clear();
                                            continue;
                                        }

                                        if (month < 1 || month > 12)
                                        {
                                            Console.WriteLine("Invalid month. The value must be between 1 and 12.");
                                            Console.WriteLine("Press enter to try again.");
                                            Console.Write(">> ");
                                            Console.ReadLine();
                                            Console.Clear();
                                            validMonth = false;
                                            continue;
                                        }
                                        
                                        systemLogic.PrintEvents(month);
                                        
                                    } while (!validMonth);
                                    break;
                                }
  
                            }

                            if (subOption >= 1 && subOption <= 4)
                                Console.WriteLine("Press enter to return to the submenu.");
                            else
                            {
                                Console.WriteLine("Invalid option. The value must be between 1 and 5.");
                                Console.WriteLine("Please, press enter to try again.");
                            }
                            Console.Write(">> ");
                            Console.ReadLine();
                            Console.Clear();
                        }
                        while (subOption != 5) ;
                        break;
                    }
                    //exit
                    case 8:
                    {
                         break;
                    }
                    //invalid input
                    default:
                    {
                        Console.WriteLine("Invalid option. The value must be between 1 and 7.");
                        Console.WriteLine("Please, press enter to try again.");
                        Console.Write(">> ");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    }
                }

            } while (option != 8);
            
            //closing program
            Console.WriteLine("\nThanks to come ;)");
            Console.WriteLine("Press any key to close program...");
        }
        catch (Exception)
        {
            Console.Clear();
            Console.WriteLine("An error occurred.");
        }
        Console.Write(">> ");
        Console.ReadKey();
    }
}