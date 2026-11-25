using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace redactor_qwiz
{
    internal class questions_list
    {
        public class QuestionsList
        {
            public ObservableCollection<questions_qwiz> Questions { get; } = new();

            public void AddQuestions(string question, string answer1, string answer2,
                                     string answer3, int rightAnswer)
            {
                Questions.Add(new questions_qwiz(question, answer1, answer2, answer3, rightAnswer));
            }

            public void DeleteQuestions(string questionText)
            {
                questions_qwiz delet_question = null; // переменная типа questions_qwiz хранящая ссылку на обьект
                foreach (var q in Questions)
                {
                    if (q.Question == questionText)  
                    {
                        delet_question = q;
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
                foreach (var q in Questions)
                {
                    questionNames.Add(q.Question);  
                }
                return questionNames;
            }

            public void SaveToJson(string path)
            {
                string json = JsonSerializer.Serialize(Questions);
                File.WriteAllText(path, json);
            }

            public void LoadFromJson(string path)
            {
                if (File.Exists(path))
                {
                    Questions.Clear();
                    string json = File.ReadAllText(path);
                    JsonDocument document = JsonDocument.Parse(json);
                    foreach (JsonElement questionElement in document.RootElement.EnumerateArray())
                    {
                        string questions = questionElement.GetProperty("question").GetString();
                        string answer1 = questionElement.GetProperty("answer1").GetString();
                        string answer2 = questionElement.GetProperty("answer2").GetString();
                        string answer3 = questionElement.GetProperty("answer3").GetString();
                        int right_answer = questionElement.GetProperty("right_answer").GetInt32();
                        AddQuestions(questions, answer1, answer2, answer3, right_answer);
                    }
                }
            }
        }
    }
}
