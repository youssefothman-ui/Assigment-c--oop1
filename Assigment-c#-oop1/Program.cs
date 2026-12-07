using static Assigment_c__oop1.DeliveryAddress;
using static Assigment_c__oop1.DeliveryAddress.Shipment;

namespace Assigment_c__oop1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //a) What happens when a DeliveryAddress
            //variable is copied into another variable and the copy is modified?

            // Answer:

            // DeliveryAddress is a Value Type (struct).
            // When we copy it, a new independent copy is created.
            // Modifying the copy does not affect the original variable.


            //b) What happens when a Customer variable is copied into
            //another variable and one variable modifies the object?

            // Answer:

            // Customer is a Reference Type (class).
            // When we copy it, both variables refer to the same object in memory.
            // Modifying the object through one variable affects the other variable.
            #endregion


            #region Q2
            //a) Identify at least three problems with
            //this design from an encapsulation perspective.

            // Answer:

            // 1. All fields are public, so anyone can access and modify them directly.

            // 2. There is no data validation.
            //    Weight can be negative or zero.

            // 3. Description can be null or empty.

            // 4. DeliveryFee can be negative.

            // 5. The internal data is not protected.

            //b) How can private fields and public properties improve this design?

            // Answer:

            // 1. Make fields private to protect data.

            // 2. Use public properties to control access.

            // 3. Add validation inside the set accessor.

            // 4. Prevent invalid values from being assigned.

            // 5. Keep the previous valid value if an invalid value is assigned.
            #endregion


            #region practical

          
                DeliveryCenter center = new DeliveryCenter();

                // Enter Shipment Data

                Console.WriteLine("Enter Shipment 1 Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = Convert.ToDecimal(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int building = Convert.ToInt32(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, building);

                Shipment shipment =
                    new Shipment(code, description, weight, fee, address);

                center.AddShipment(shipment);

                Console.WriteLine();
                Console.WriteLine("Shipment added successfully.");

                // Print All Shipments

                Console.WriteLine();
                Console.WriteLine("--- All Shipments");

                Shipment s = center[0];

                Console.WriteLine("---Tracking Code:");
                Console.WriteLine(s.TrackingCode +
                    " Description: " + s.Description);

                Console.WriteLine("Weight: " + s.Weight + " KG");
                Console.WriteLine("Delivery Fee: " + s.DeliveryFee + " EGP");

                Console.WriteLine("Destination: " +
                    s.Destination.GetFullAddress());

                Console.WriteLine("Estimated Cost: " +
                    s.EstimatedCost + " EGP");

                // Search Shipment

                Console.WriteLine();

                Console.Write("Enter a tracking code to search: ");
                string searchCode = Console.ReadLine();

                Shipment found = center[searchCode];

                if (!string.IsNullOrEmpty(found.TrackingCode))
                {
                    Console.WriteLine("Shipment found: " +
                        found.TrackingCode + " - " + found.Description);
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                // Struct Copy Test

                Console.WriteLine();
                Console.WriteLine("--- Struct Copy Test ---");

                DeliveryAddress original =
                    new DeliveryAddress("Cairo", "Tahrir Street", 15);

                DeliveryAddress copied = original;

                copied.Street = "Makram Ebeid Street";
                copied.BuildingNumber = 20;

                Console.WriteLine("Original Address: " +
                    original.GetFullAddress());

                Console.WriteLine("Copied Address: " +
                    copied.GetFullAddress());
            }

            #endregion
        }
    }

