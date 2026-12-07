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
        }
    }
}
