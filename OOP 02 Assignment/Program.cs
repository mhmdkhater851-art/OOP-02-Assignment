namespace OOP_02_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //Answer the following questions:
            //a) What is the difference between a class and a struct?

            // Value Type: Class ==> Reference type - Struct ==> Value type
            // Stored in: Class ==> Heap - Struct ==> Stack
            //Assignment: Class ==> Copies the reference - Stack ==> Copies the vlaue
            //Default CTOR: Class ==> Provided if none defiend - stack==> Always exists parameterless CTOR
            // Class ==> Can be Null - Struct ==> Cannot be null

            //b) Why are classes more suitable than structs for large applications?
            // Classes best for modeling real world entities :
            // They support inheritance which is essential for organizing complex related object hierarchies.
            //They use reference semantics avoiding the overhead of copying large amounts of data when passed around.
            #endregion
        }
    }
}
