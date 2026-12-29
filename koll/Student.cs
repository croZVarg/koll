using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public enum Stage
    {
        elementary, 
        secondary,  
        higher
    }

    public class Student
    {
        public string FIO { get; set; }
        public int Grade { get; set; }
        public double Performance { get; set; }
        public Stage Stage { get; set; }

        public Student(string fio, int grade, double performance)
        {
            FIO = fio;
            Grade = grade;
            Performance = performance;
            UpdateStage();
        }

        private void UpdateStage()
        {
            if (Grade >= 1 && Grade <= 4)
                Stage = Stage.elementary;
            else
                if (Grade >= 5 && Grade <= 8)
                    Stage = Stage.secondary;
                else
                    Stage = Stage.higher;
        }

        public void Pass()
        {
            if (Grade < 11)
            {
                Grade++;
                UpdateStage();
            }
        }
    }
}
