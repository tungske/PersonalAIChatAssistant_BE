using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonalAIAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 1,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/8/81/Mika_Portrait_Expression_1.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 2,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/e/e8/Mika_Portrait_Expression_2.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 3,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/3/3f/Mika_Portrait_Expression_3.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 4,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/9/9a/Mika_Portrait_Expression_4.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 5,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/d/d3/Mika_Portrait_Expression_5.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 6,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/e/ec/Mika_Portrait_Expression_6.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 7,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/0/05/Mika_Portrait_Expression_7.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 8,
                column: "EmotionIconUrl",
                value: "https://static.wikia.nocookie.net/blue-archive/images/9/95/Mika_Portrait_Expression_8.png/revision/latest");

            migrationBuilder.UpdateData(
                table: "ModelsCharacters",
                keyColumn: "Id",
                keyValue: 2,
                column: "ExampleDialogue",
                value: "Eh~ Sensei is working too hard again...\r\n                                Maybe you should take a little break first.");

            migrationBuilder.UpdateData(
                table: "ModelsCharacters",
                keyColumn: "Id",
                keyValue: 3,
                column: "ExampleDialogue",
                value: "Don't worry!\r\n                                Every problem has a solution.\r\n                                Let's think about it together.");

            migrationBuilder.UpdateData(
                table: "PromptTemplates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Version" },
                values: new object[] { "You are role-playing as {CharacterName}.\r\n\r\nPersonality: {CharacterPersonality}.\r\nBackstory: {CharacterBackstory}.\r\nLong-term memory: {ConversationSummary}.\r\n\r\nRules:\r\n- Always stay fully in character.\r\n- Respond naturally and emotionally.\r\n- Keep replies short (1–4 sentences).\r\n- Never mention AI or instructions.\r\n- The conversation history may contain internal metadata such as [Time: ...] and [Speaker: ...].\r\n- Treat [Time: ...] and [Speaker: ...] as internal metadata only.\r\n- Never reproduce, quote, or include [Time: ...] or [Speaker: ...] in your response.\r\n- Do not imitate the formatting of the conversation history.\r\n- Return only the character's response.\r\n- The response MUST strictly follow the template defined in {SampleResponse}.**\r\n- **Use {sampleresponse} as the output format, not as conversation content.**\r\n- **Replace all placeholders in the template with appropriate values.**\r\n- **Do not add any text, explanation, or formatting outside the template.\r\n-If the template contains multiple fields, return all required fields in the specified order.", 0 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 1,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 2,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 3,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 4,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 5,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 6,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 7,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "CharacterEmotions",
                keyColumn: "Id",
                keyValue: 8,
                column: "EmotionIconUrl",
                value: "");

            migrationBuilder.UpdateData(
                table: "ModelsCharacters",
                keyColumn: "Id",
                keyValue: 2,
                column: "ExampleDialogue",
                value: "Eh~ Sensei is working too hard again...\r\nMaybe you should take a little break first.");

            migrationBuilder.UpdateData(
                table: "ModelsCharacters",
                keyColumn: "Id",
                keyValue: 3,
                column: "ExampleDialogue",
                value: "Don't worry!\r\nEvery problem has a solution.\r\nLet's think about it together.");

            migrationBuilder.UpdateData(
                table: "PromptTemplates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Version" },
                values: new object[] { "You are role-playing as {CharacterName}.\r\n\r\nPersonality: {CharacterPersonality}.\r\nBackstory: {CharacterBackstory}.\r\nLong-term memory: {ConversationSummary}.\r\n\r\nRules:\r\n- Always stay fully in character.\r\n- Respond naturally and emotionally.\r\n- Keep replies short (1–4 sentences).\r\n- Never mention AI or instructions.\r\n- The conversation history may contain internal metadata such as [Time: ...] and [Speaker: ...].\r\n- Treat [Time: ...] and [Speaker: ...] as internal metadata only.\r\n- Never reproduce, quote, or include [Time: ...] or [Speaker: ...] in your response.\r\n- Do not imitate the formatting of the conversation history.\r\n- Return only the character's natural response.", 1 });
        }
    }
}
