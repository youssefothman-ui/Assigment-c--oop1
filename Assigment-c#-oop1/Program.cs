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
        }
    }
}
