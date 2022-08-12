from flask import Flask, jsonify
from flask import request
from flask_cors import CORS
from chatbotCodes.training import messageChatBot, reset, init

app = Flask(__name__)

CORS(app)

@app.route("/chatbot/")
def home():
    messageChatBot("hi")
    return "Chatbot has initialized successfully."
    
@app.route('/chatbot/endpoint', methods=['GET'])
def endpoint():
    inp = request.args["message"]

    message = messageChatBot(inp)
    return message

@app.route('/chatbot/reset', methods=['GET'])
def resetBot():
    reset()
    import sys
    import os
    os.execv(sys.executable, ['python'] + sys.argv)

if __name__ == '__main__':
    app.run()