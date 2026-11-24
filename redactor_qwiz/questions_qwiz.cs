using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Text.Json.Serialization;
namespace redactor_qwiz
{
        public class questions_qwiz
        {
            //Свойства класса — доступны для чтения снаружи,
            //изменяются только изнутри класса (через конструктор)
            [JsonInclude]
            public string questions { get; private set; }
            [JsonInclude]
            public string answer1 { get; private set; }
            [JsonInclude]
            public string answer2 { get; private set; }
            [JsonInclude]
            public string answer3 { get; private set; }
            [JsonInclude]
            public bool right_answer { get; private set; }

            //Конструктор класса
            public questions_qwiz(string questions, string answer1, string answer2, string answer3, bool right_answer)
            {
                this.questions = questions;
                this.answer1 = answer1;
                this.answer2 = answer2;
                this.answer3 = answer3;
                this.right_answer = right_answer;
            }

        }
    }


