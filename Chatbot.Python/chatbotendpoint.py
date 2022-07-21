from flask import Flask, jsonify
from flask import request
from flask_cors import CORS
from chatbotCodes.training import messageChatBot

app = Flask(__name__)

CORS(app)

@app.route("/chatbot/")
def home():
    return "Hello, This is the Flask App in IIS Server."
    
@app.route('/chatbot/endpoint', methods=['GET'])
def endpoint():
    inp = request.args["message"]

    messageArray = messageChatBot(inp)
    return jsonify(
        responses=messageArray
    )

if __name__ == '__main__':
    app.run(host="0.0.0.0", port=5000)