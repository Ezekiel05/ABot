from flask import Flask, jsonify
from flask import request
from flask_cors import CORS
from chatbotCodes.training import messageChatBot, reset

app = Flask(__name__)

CORS(app)

@app.route("/chatbot/")
def home():
    messageChatBot("initialize")
    return "Chatbot has initialized successfully."
    
@app.route('/chatbot/endpoint', methods=['GET'])
def endpoint():
    inp = request.args["message"]

    message = messageChatBot(inp)
    return message

mainModelFolder = "modelAndDataFiles"
@app.route('/chatbot/reset', methods=['GET'])
def resetBot():
    reset(mainModelFolder)
    # import sys
    # import os
    # os.execv(sys.executable, ['python'] + sys.argv)

if __name__ == '__main__':
    app.run()