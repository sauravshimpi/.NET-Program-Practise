namespace InterfaceOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            while(true)
            {
                Console.WriteLine("Enter Your Database Choice : 1.MySQL 2. Oracle Db 3.SqlServer");
                int dbchoice = Convert.ToInt32(Console.ReadLine());

                DataBaseFactory factory = new DataBaseFactory();
                IDatabase dObj = factory.GetSomeDatabase(dbchoice);
                if(dObj !=  null)
                {
                    Console.WriteLine("Enter Your database operation choices 1. Insert 2. Update 3. Delete");
                    int opChoice = Convert.ToInt32(Console.ReadLine());

                    switch(opChoice)
                    {
                        case 1:
                            {
                                dObj.Insert();
                                break;
                                
                            }
                        case 2:
                            {
                                dObj.Update();
                                break;
                            }
                        case 3:
                            {
                                dObj.Delete();
                                break;
                            }
                        default:
                            {
                                Console.WriteLine("Invalid db Operation Choices");
                                break;

                            }
                    }
                    Console.WriteLine("Do You Want to Continue.. Y/N");
                    string ynchoice = Console.ReadLine().ToUpper();

                    if(ynchoice == "N")
                    {
                        break;

                    }
                }
            }
        }


        //////////////////////////////////////////
        
        public interface IDatabase
        {
            void Insert();
            void Update();
            void Delete();

        }

        public class DataBaseFactory
        {
            //public IDatabase GetSomeDatabase(int dbchoice)
            public IDatabase GetSomeDatabase(int dbchoice)
            {
                IDatabase obj = null;
                switch (dbchoice)
                {
                    case 1:
                        {
                            Console.WriteLine("---------------");
                            obj = new MySqlServer();
                            break;

                        }
                    case 2:
                        {
                            obj = new OracleServer();
                            break;

                        }
                    case 3:
                        {
                            obj = new SqlServer();
                            break;

                        }

                    default:
                        {
                            Console.WriteLine("Invalid Choices");
                            obj = null;
                            break;

                        }

                        
                }
                return obj;
            }


            public class MySqlServer : IDatabase
            {
                public void Insert()
                {
                    Console.WriteLine("Insert Operation done for the MySql Database");

                }

                public void Update()
                {
                    Console.WriteLine("Update Operation done for the Mysql Database");

                }
                public void Delete()
                {
                    Console.WriteLine("Delete Operation done for the Mysql Database");

                }
            }

            public class OracleServer : IDatabase
            {

                public void Insert()
                    {
                    Console.WriteLine("Insert Operation Done for the OracleServer");

                    }
                public void Update()
                {
                    Console.WriteLine("Update Operation done for the OracleServer");

                }
                public void Delete()
                {
                    Console.WriteLine("Delete Operation done for the Oracle Server");

                }

            }

            public class SqlServer :IDatabase
            {
                public void Insert()
                {
                    Console.WriteLine("Insert Operation Done for the Sql Server");

                }
                public void Update ()
                {
                    Console.WriteLine("Update Operation Done for the SqlServer");

                }
                public void Delete()
                {
                    Console.WriteLine("Delete Operation Done for the SqlServer");

                }
            }

            }   


        }
    }
