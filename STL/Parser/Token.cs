namespace STL.Parser
{
    public class Token
    {
        private TokenType type;
        private string text;

        public Token()
        {
        }

        public Token(TokenType type, string text)
        {
            this.type = type;
            this.text = text;
        }

        public Token(TokenType type)
        {
            this.type = type;
            text = "";
        }
        public TokenType GetTokenType() { return type; }
        public string GetText() { return text; }
        public void SetTokenType(TokenType type) { this.type = type; }
        public void SetText(string text) { this.text = text; }
    }
}
