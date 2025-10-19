using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI; // Use TextMeshPro for UI

[System.Serializable]
public class Question
{
    public string questionText = "";
    public string[] choices = new string[4]; // always initialize array
    public int correctAnswerIndex = 0;

    // Optional constructor for convenience
    public Question(string questionText, string[] choices, int correctAnswerIndex)
    {
        this.questionText = questionText;
        this.choices = choices;
        this.correctAnswerIndex = correctAnswerIndex; // Fixed ambiguity by using 'this.'
    }

}

public class QuestionManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Text questionTextUI;
    public Text[] choiceTexts; // Assign 4 TextMeshPro Text components in Inspector

    [Header("Quiz Settings")]
    public int questionsToAsk = 5;

    private Question[] questions;
    private List<int> askedQuestions = new List<int>();
    private Question currentQuestion;

    public GameObject questionPanel;

    private void Awake()
    {
        questionPanel.SetActive(false);
    }

    public void togglePanel()
    {
        questionPanel.SetActive(!questionPanel.activeSelf);
        if (questionPanel.activeSelf)
        {
            ShowRandomQuestion();
            InitializeQuestions();
        }
    }

    
    void Start()
    {
        InitializeQuestions();
    }

    void InitializeQuestions()
    {
        askedQuestions.Clear();
        questions = new Question[]
        {
            new Question("What is the primary purpose of a budget?",
                new string[] { "To track income and expenses", "To invest in stocks", "To avoid taxes", "To borrow more money" },
                0
            ),
            new Question("Which of the following is considered a fixed expense?",
                new string[] { "Rent", "Groceries", "Clothing", "Entertainment" },
                0
            ),
            new Question("What does APR stand for in finance?",
                new string[] { "Annual Percentage Rate", "Applied Profit Ratio", "Asset Payment Report", "Adjusted Price Ratio" },
                0
            ),
            new Question("Diversifying your investments helps to:",
                new string[] { "Increase risk", "Lower risk", "Avoid taxes", "Guarantee profit" },
                1
            ),
            new Question("Which is generally considered a good financial habit?",
                new string[] { "Spending more than you earn", "Tracking expenses", "Avoiding savings", "Relying on credit cards" },
                1
            ),
            new Question("An emergency fund is used to:",
                new string[] { "Pay for vacations", "Cover unexpected expenses", "Invest in stocks", "Buy luxury items" },
                1
            ),
            new Question("Which of the following is a variable expense?",
                new string[] { "Rent", "Car insurance", "Electricity bill", "Mortgage" },
                2
            ),
            new Question("A credit score measures:",
                new string[] { "Income level", "Debt repayment history", "Savings account balance", "Stock portfolio size" },
                1
            ),
            new Question("Compound interest means:",
                new string[] { "Interest only on principal", "Interest on principal plus previous interest", "Interest that decreases over time", "No interest earned" },
                1
            ),
            new Question("Which account typically earns interest?",
                new string[] { "Checking account", "Savings account", "Credit card account", "Debit card account" },
                1
            ),
            new Question("The purpose of insurance is to:",
                new string[] { "Provide guaranteed profit", "Protect against financial loss", "Increase your wealth quickly", "Avoid taxes" },
                1
            ),
            new Question("Investing in stocks is generally considered:",
                new string[] { "Risk-free", "High risk/high reward", "Illegal", "A fixed income strategy" },
                1
            ),
            new Question("Which of the following is an example of a liability?",
                new string[] { "House", "Car loan", "Stocks", "Cash savings" },
                1
            ),
            new Question("A checking account is primarily used for:",
                new string[] { "Saving money long-term", "Daily transactions and bills", "Investments", "Retirement funds" },
                1
            ),
            new Question("Which of the following can negatively affect your credit score?",
                new string[] { "Paying bills on time", "Defaulting on a loan", "Using a debit card", "Having a savings account" },
                1
            ),
            new Question("A 401(k) is:",
                new string[] { "A type of checking account", "A retirement savings plan", "A credit card type", "A loan" },
                1
            ),
            new Question("Inflation causes:",
                new string[] { "Prices to decrease", "Prices to increase over time", "Income to remain fixed", "Debt to disappear" },
                1
            ),
            new Question("The best way to reduce debt is to:",
                new string[] { "Ignore bills", "Pay more than the minimum payment", "Take out more loans", "Spend more money" },
                1
            ),
            new Question("Which of the following is a long-term financial goal?",
                new string[] { "Buying lunch", "Saving for retirement", "Paying for groceries", "Daily transportation" },
                1
            ),
            new Question("The stock market is primarily used for:",
                new string[] { "Buying groceries", "Investing in companies", "Paying bills", "Opening bank accounts" },
                1
            )
        };

    }

    public void ShowRandomQuestion()
    {
        if (askedQuestions.Count >= Mathf.Min(questionsToAsk, questions.Length))
        {
            togglePanel();
            Debug.Log("All questions have been asked!");
            return;
        }

        int randomIndex;
        do
        {
            randomIndex = Random.Range(0, questions.Length);
        } while (askedQuestions.Contains(randomIndex));

        askedQuestions.Add(randomIndex);
        currentQuestion = questions[randomIndex];
        DisplayQuestion(currentQuestion);
    }

    void DisplayQuestion(Question q)
    {
        questionTextUI.text = q.questionText;

        for (int i = 0; i < choiceTexts.Length; i++)
        {
            choiceTexts[i].text = q.choices[i];
        }
    }

    public void AnswerSelected(int choiceIndex)
    {
        if (currentQuestion == null) return;

        if (choiceIndex == currentQuestion.correctAnswerIndex)
            Debug.Log("Correct!");
        else
            Debug.Log("Wrong!");

        ShowRandomQuestion();
    }
}
