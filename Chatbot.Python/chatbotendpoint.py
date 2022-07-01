from flask import Flask
from flask import request
from flask_cors import CORS
from chatbotPackages.chatbot import messageChatBot

app = Flask(__name__)

CORS(app)

@app.route("/")
def home():
    return "Hello, This is the Flask App in IIS Server."
    
@app.route('/endpoint', methods=['GET'])
def endpoint():
    inp = request.args["message"]

    return messageChatBot(inp)

if __name__ == '__main__':
    app.run()