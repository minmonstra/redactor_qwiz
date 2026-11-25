using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace redactor_qwiz
{
    internal class questions_list
    {
        public class QuestionsList
        {
        public ObservableCollection<questions_qwiz> Questions { get; } = new ();

            public void AddQuestions(string question, string answer1, string answer2,
                                     string answer3, int rightAnswer)
            {
                Questions.Add(new questions_qwiz(question, answer1, answer2, answer3, rightAnswer));
            }
            public void DeleteQuestions(string questionText)
            {

                questions_qwiz delet_question = null; // переменная типа questions_qwiz хранящий ссылку на обьект 
                foreach (var question in Questions)
                {
                    if (question.Questions == questionText)
                    {
                        delet_question = question;
                        break;
                    }

                }
                if (delet_question != null)
                {
                    Questions.Remove(delet_question);
                }
            }

            public List<string> GetListOfQuestions()
            {
                List<string> questionNames = new List<string>();
                foreach (var question in questions)
                {
                    questionNames.Add(question.Questions);
                }
                return questionNames;
            }

            public void SaveToJson(string path)
            {
                string json = JsonSerializer.Serialize(questions);
                File.WriteAllText(path, json);
            }

            public void LoadFromJson(string path)
            {
                if (File.Exists(path))
                {
                    questions.Clear();
                    string json = File.ReadAllText(path);
                    JsonDocument document = JsonDocument.Parse(json);
                    foreach (JsonElement questionElement in document.RootElement.EnumerateArray())
                    {
                        string questions = questionElement.GetProperty("Questions").GetString();
                        string answer1 = questionElement.GetProperty("Answer1").GetString();
                        string answer2 = questionElement.GetProperty("Answer2").GetString();
                        string answer3 = questionElement.GetProperty("Answer3").GetString();
                        bool right_answer = questionElement.GetProperty("RightAnswer").GetBoolean();
                        AddQuestions(questions, answer1, answer2, answer3, right_answer);
                    }

                }


            }
        }
    }
}
}