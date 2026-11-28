using GoalsCreaterAndTracker.Data;
using GoalsCreaterAndTracker.Models;
using OpenAI.Chat;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace GoalsCreaterAndTracker.Services
{
    public class OpenAiGoalService
    {
        public async Task<Goal?> GenerateGoalAsync(string userPrompt)
        {
            Settings? settings;
            using (var db = new AppDbContext())
            {
                settings = db.Settings.FirstOrDefault();
            }

            string apiKey = EncryptionHelper.Decrypt(settings?.OpenAIKey ?? string.Empty);
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Please enter your OpenAI API key in Settings first.");

            string model = string.IsNullOrWhiteSpace(settings?.OpenAIModel)
                ? "gpt-4o-mini"
                : settings.OpenAIModel;

            string categories = string.Join("\", \"", Enum.GetNames<GoalCategory>());
            string priorities = string.Join("\", \"", Enum.GetNames<GoalPriority>());

            ChatClient client = new(model: model, apiKey: apiKey);

            ChatCompletionOptions options = new()
            {
                ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                    jsonSchemaFormatName: "goal_plan",
                    jsonSchema: BinaryData.FromString($$"""
                    {
                        "type": "object",
                        "properties": {
                            "Title": { "type": "string" },
                            "Description": { "type": "string" },
                            "Priority": { "type": "string", "enum": ["{{priorities}}"] },
                            "Category": { "type": "string", "enum": ["{{categories}}"] },
                            "Steps": {
                                "type": "array",
                                "items": {
                                    "type": "object",
                                    "properties": {
                                        "Description": { "type": "string" }
                                    },
                                    "required": ["Description"],
                                    "additionalProperties": false
                                }
                            }
                        },
                        "required": ["Title", "Description", "Priority", "Category", "Steps"],
                        "additionalProperties": false
                    }
                    """),
                    jsonSchemaIsStrict: false)
            };

            List<ChatMessage> messages =
            [
                new SystemChatMessage("You are a helpful productivity assistant. Break the user's goal request into a clear title, description, priority, category, and actionable sequential steps."),
                new UserChatMessage(userPrompt)
            ];

            ChatCompletion completion = await client.CompleteChatAsync(messages, options);
            string jsonResponse = completion.Content.FirstOrDefault()?.Text ?? string.Empty;

            var serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            var goal = JsonSerializer.Deserialize<Goal>(jsonResponse, serializerOptions);

            if (goal != null)
            {
                int defaultDays = settings?.DefaultGoalDuration > 0 ? settings.DefaultGoalDuration : 30;
                goal.StartDate = DateTime.Today;
                goal.DueDate = DateTime.Today.AddDays(defaultDays);
            }

            return goal;
        }
    }
}
