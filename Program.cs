namespace oop_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            //a)Only the memory reference (pointer/address) stored in the Stack is copied from the first variable to the second.
            //b)No, it does not create a new object. No additional memory is allocated on the Heap; instead, a second reference is created for the existing object.
            //c1)creates another variable pointing to the same underlying object in memory
            //c2)allocates a brand-new, independent instance on the Heap with duplicated data
            #endregion

            #region Q2
            //a)A Shallow Copy creates a new object and copies all field values from the original object
            //b)A Deep Copy creates a completely independent new object and recursively creates new copies of all reference-type objects contained within the original object.
            //c)Both the original object and the copied object continue pointing to the same inner reference-type instance in memory
            //d)A brand-new, separate instance of each reference-type member is allocated for the copy
            //e)When duplicating an existing customer shipment or order as a draft to modify the delivery destination or test pricing scenarios without corrupting the original record stored in the system.
            #endregion

            #region Q3

            //a1)Belongs to the class itself rather than any specific object
            //a2)Belongs to a specific object instance
            //b)A static method belongs to the class and is called using the class name without instantiating an object
            //c)A static constructor is a parameterless constructor used to initialize static data of a class
            //d)A static class is a sealed class that can only contain static members (commonly used for helper/utility methods)

            #endregion

            #region Q4

            //a)An extension method allows you to add new methods to an existing class or type without modifying its original source code
            //b)The this modifier must precede the first parameter specifying the type being extended
            //c)It must be declared as a static method inside a top-level static class
            //d)No, because under the hood it is just an external static method

            #endregion

            #region Q5

            //a)A partial class allows the definition of a single class to be split across two or more .cs files using the partial keyword
            //b)To organize large classes into logical concerns, allow multiple developers to work on the same class simultaneously without merge conflicts
            //c)A partial method has its signature declared in one part of a partial class and its optional implementation defined in another part of the same partial class
            //d)The C# compiler automatically removes both the method declaration and all calls to it at compile time
            #endregion


            #region Q6

            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");
            Console.WriteLine($"Initial Shipments Count: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments..");
            Shipment shipment1 = new StandardShipment("SH001", 3, new DeliveryAddress("10 Tahrir St", "Cairo", "Egypt"));
            Shipment shipment2 = new ExpressShipment("SH002", 2, new DeliveryAddress("25 El-Horreya Rd", "Alexandria", "Egypt"));
            Shipment shipment3 = new InternationalShipment("SH003", 8, new DeliveryAddress("5th Avenue", "New York", "USA"));
            shipment2.UpdateTrackingStatus("Out For Delivery");
            shipment3.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            Shipment assignedShipment = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object: {ReferenceEquals(shipment1, assignedShipment)}");
            Shipment copiedShipment = shipment1.CopyShipment();
            Console.WriteLine($"Copied Shipment   : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object after CopyShipment(): {ReferenceEquals(shipment1, copiedShipment)}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            Shipment shallowCopy = shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Address.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Address.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowCopy.Address.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(shipment1.Address, shallowCopy.Address)}");
            shipment1.Address.City = "Cairo";
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Address.City}");
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Address.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {shipment1.Address.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepCopy.Address.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {ReferenceEquals(shipment1.Address, deepCopy.Address)}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());
            Console.WriteLine($"SH001 Is Delivered: {shipment1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {shipment3.IsDelivered()}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Class & Partial Method");
            shipment1.UpdateTrackingStatus("Delivered");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            #endregion
        }
    }
}
