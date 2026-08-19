using System.ComponentModel;
using System.Diagnostics.Contracts;
using System.Reflection.Metadata;

namespace C48_G01_OOP4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //part1
            // a) What is Abstraction ?
            // Abstraction is hiding complex internal code and exposing only essential features.It focuses on what an object does rather than how it does it (implemented via Abstract Classes and Interfaces).

            //b) Why is it a core OOP pillar?

            //Reduces Complexity: Allows working with high-level logic without getting bogged down by details.

            //Easier Maintenance: Internal logic can be updated without breaking existing code.

            //Enforces Standards: Provides a clear blueprint/contract that other components must follow.

            //Protects Logic: Exposes only necessary controls, preventing unintended interference.





            //a) Difference Between Abstract Class and Interface

            //            Abstract Class

            //Relationship: "is-a"(used for closely related classes).

            //Inheritance: A class can inherit from only one abstract class.

            //State/Variables: Can store instance state and non-constant variables.

            //Methods: Can contain both abstract (without body) and concrete(with body) methods.

            //Interface

            //Relationship: "can-do" (used to add capabilities across unrelated classes).

            //Inheritance: A class can implement multiple interfaces.

            //State / Variables: Can only contain constants(public static final).

            //Methods: Primarily defines abstract method contracts without internal implementation.




            //b) When to Choose an Interface

            //To define shared capability across unrelated classes

            //When you need multiple inheritance of type.

            //To define a contract without storing instance state or implementation.

            //c) Multiple Inheritance

            //Multiple Abstract Classes? No(limited by single inheritance).

            //Multiple Interfaces? Yes(a class can implement multiple interfaces).



      

                DeliveryCenter center = new DeliveryCenter();
                center.CenterName = "Delivery Center";

                Driver driver = new Driver(
                    1,
                    "Ahmed Ali",
                    "01012345678"
                );

                center.Driver = driver;


                // ==========================================
                // Create Standard Shipment
                // ==========================================

                StandardShipment standard = new StandardShipment(
                    "SH001",
                    "Laptop",
                    10,
                    45,
                    new DeliveryAddress(
                        "Cairo",
                        "Nasr City",
                        10
                    )
                );


                // ==========================================
                // Create Express Shipment
                // ==========================================

                ExpressShipment express = new ExpressShipment(
                    "SH002",
                    "Phone",
                    5,
                    45,
                    new DeliveryAddress(
                        "Giza",
                        "Dokki",
                        20
                    ),
                    30
                );


                // ==========================================
                // Create International Shipment
                // ==========================================

                InternationalShipment international = new InternationalShipment(
                    "SH003",
                    "Documents",
                    20,
                    100,
                    new DeliveryAddress(
                        "Cairo",
                        "Heliopolis",
                        15
                    ),
                    "Germany",
                    60
                );


                // ==========================================
                // Add Shipments to Delivery Center
                // ==========================================

                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);


                // ==========================================
                // Print All Shipment Details
                // ==========================================

                center.PrintAllShipments();


                // ==========================================
                // Print Tracking Status
                // ==========================================

                Console.WriteLine();
                Console.WriteLine("==========================================");
                Console.WriteLine("Tracking Status");
                Console.WriteLine("==========================================");

                center.PrintTrackingStatuses();


                // ==========================================
                // Delivery Report
                // ==========================================

                DeliveryReport report = new DeliveryReport();


                // ==========================================
                // Print Insurance
                // ==========================================

                Console.WriteLine();
                Console.WriteLine("==========================================");
                Console.WriteLine("Insurance");
                Console.WriteLine("==========================================");

                report.PrintInsurance(standard);
                report.PrintInsurance(express);
                report.PrintInsurance(international);


                // ==========================================
                // ITrackable[] - Interface Polymorphism
                // ==========================================

                Console.WriteLine();
                Console.WriteLine("==========================================");
                Console.WriteLine("ITrackable Array");
                Console.WriteLine("==========================================");

                ITrackable[] trackableShipments =
                {
                standard,
                express,
                international
            };

                foreach (ITrackable shipment in trackableShipments)
                {
                    report.PrintShipment(shipment);
                }


                // ==========================================
                // IInsurable[] - Interface Polymorphism
                // ==========================================

                Console.WriteLine();
                Console.WriteLine("==========================================");
                Console.WriteLine("IInsurable Array");
                Console.WriteLine("==========================================");

                IInsurable[] insurableShipments =
                {
                standard,
                express,
                international
            };

                foreach (IInsurable shipment in insurableShipments)
                {
                    Console.WriteLine(
                        $"Insurance Cost: {shipment.CalculateInsurance()} EGP"
                    );
                }


                // ==========================================
                // Final Message
                // ==========================================

                Console.WriteLine();
                Console.WriteLine("==========================================");
                Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
                Console.WriteLine("==========================================");
            }
        }
    }

