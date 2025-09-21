using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice2109.Models
{
    public enum OperationEnum
    {
        Plus = 1,

        Minus = 2,

        Umnozhenie = 3,

        Delenie = 4
    }

    public class Operation
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public double Number1 { get; set; }

        public double Number2 { get; set; }

        public double Result
        {
            get
            {
                switch (Id)
                {
                    case (int)OperationEnum.Plus:
                        return Number1 + Number2;
                    case (int)OperationEnum.Minus:
                        return Number1 - Number2;
                    case (int)OperationEnum.Umnozhenie:
                        return Number1 * Number2;
                    case (int)OperationEnum.Delenie:
                        return Number1 / Number2;
                }

                return 0;
            }
        }

        public static Operation Plus = new() { Id = 1, Name = "Plus" };
        public static Operation Minus = new() { Id = 2, Name = "Minus" };
        public static Operation Umnozhenie = new() { Id = 3, Name = "Умножение" };
        public static Operation Delenie = new() { Id = 4, Name = "Деление" };

    }

    public class OperationRepository
    {
        public List<Operation> GetAll() {  return new List<Operation>() {Operation.Plus, Operation.Minus, Operation.Umnozhenie, Operation.Delenie }; }

        public Operation GetById(int id) { return GetAll().FirstOrDefault(f => f.Id == id) ?? new Operation(); }

    }
}
