using Npgsql;
using System.Data;

namespace P_511.KontrolnayaRabota
{
    class Program
    {
        static void Main()
        {
            Console.InputEncoding = Console.OutputEncoding = System.Text.Encoding.UTF8;
            //Задание 1.
            var conn = new NpgsqlConnection("Host=46.191.235.28;Username=postgres;Password=1111;Database=kontroha_p511");
            conn.Open();
            //Задание 2.
            using (conn)
            {
                string createTable
                = "CREATE TABLE IF NOT EXISTS \"Prepod\".salary_audit " +
                "(id SERIAL PRIMARY KEY," +
                "employee_id INT REFERENCES \"Prepod\".employees," +
                "old_salary DECIMAL(10,2)," +
                "new_salary DECIMAL(10,2)," +
                "change_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP);";

                using (var command = new NpgsqlCommand(createTable, conn))
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("Таблица salary_audit успешно создана.");
                }

                //Задание 3.
                var myTable = new DataTable();
                string SelectEmployees = 
                    "SELECT (id,full_name,position,salary) FROM " +
                    "\"Prepod\".employees WHERE salary > (SELECT avg(salary) FROM \"Prepod\".employees)";

                using (var command2 = new NpgsqlCommand(SelectEmployees, conn))
                {
                    using (var reader = command2.ExecuteReader())
                    {
                        myTable.Load(reader);
                        Console.WriteLine("Сотрудники и их данные успешно загружены.");
                    }
                    Console.WriteLine("ID | Full Name | Position | Salary");
                    foreach (DataRow row in myTable.Rows)
                    {
                        Console.WriteLine($"{row["id"]} | {row["full_name"]} | {row["position"]} | {row["salary"]}");
                    }
                }
                //Задание 4.
                //Заполнение таблицы salary_audit. (Строго по заданию)
                string InsertAudit = "INSERT INTO \"Prepod\".salary_audit(employee_id, old_salary, new_salary) " +
                    "VALUES (@empID,@empOldSalary,@empNewSalary);";

                string UpdateEmployeeTable = "UPDATE \"Prepod\".employees SET salary = @newSalary WHERE id = @empID;";

                foreach (DataRow row in myTable.Rows)
                {
                    using (var command3 = new NpgsqlCommand(InsertAudit, conn))
                    {
                        command3.Parameters.AddWithValue("empID", int.Parse($"{row["id"]}"));
                        command3.Parameters.AddWithValue("empOldSalary", double.Parse($"{row["salary"]}"));
                        command3.Parameters.AddWithValue("empNewSalary", (double.Parse($"{row["salary"]}") * 1.10));
                        command3.ExecuteNonQuery();
                    }

                    //Дополнение от себя (В таблице employee , изменить этим же сотрудникам зарплату на новую.
                    using (var command4 = new  NpgsqlCommand(UpdateEmployeeTable, conn))
                    {
                        command4.Parameters.AddWithValue("newSalary", (double.Parse($"{row["salary"]}") * 1.10));
                        command4.Parameters.AddWithValue("empID", int.Parse($"{row["id"]}"));
                        command4.ExecuteNonQuery();
                    }
                }


                //Задание 5. (Предварительно надо создать запись в таблице Departements и посмотреть АйДи отдела IT
                string UpdateSalary = "UPDATE \"Prepod\".employees SET salary = (employees.salary * 1.10) WHERE department_id = 1;";
                using (var command5 = new NpgsqlCommand(UpdateSalary,conn))
                {
                    command5.ExecuteNonQuery();
                }

                //Доп. у 5 задаче:
                string ClearAudit = "DELETE FROM \"Prepod\".salary_audit WHERE new_salary < 50000.00;";
                using (var command6 = new NpgsqlCommand(ClearAudit, conn))
                {
                    command6.ExecuteNonQuery();
                }

                conn.Close();

            }
        }
    }
}