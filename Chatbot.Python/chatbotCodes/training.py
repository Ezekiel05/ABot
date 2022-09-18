import os
import nltk
from nltk.stem.lancaster import LancasterStemmer
stemmer = LancasterStemmer()

import numpy
import tflearn
import tensorflow
import random
import json
import pickle

from tensorflow.python.framework import ops

import requests
import json
#response_API = requests.get('http://localhost:5649/IntentAndResponse')
#print(response_API.status_code)

#if response_API.status_code == 200:
#data = response_API.json()
#else:
#    with open("intents.json", encoding="utf8") as file:
#        data = json.load(file)

apiUrl = 'http://localhost/chatbotapi/IntentAndResponse' #'https://aspnetclusters-84691-0.cloudclusters.net/IntentAndResponse'
mainModelFolder = "modelAndDataFiles"
backupModelFolder = "backupModelAndDataFiles"

def reset(folderLoc):
    global response_API
    response_API = requests.get(apiUrl)
    
    global data
    data = response_API.json()
    
    if os.path.exists(folderLoc + "/checkpoint"):
        os.remove(folderLoc + "/checkpoint")
    if os.path.exists(folderLoc + "/data.pickle"):
        os.remove(folderLoc + "/data.pickle")
    if os.path.exists(folderLoc + "/model.tflearn.data-00000-of-00001"):
        os.remove(folderLoc + "/model.tflearn.data-00000-of-00001")
    if os.path.exists(folderLoc + "/model.tflearn.index"):
        os.remove(folderLoc + "/model.tflearn.index")
    if os.path.exists(folderLoc + "/model.tflearn.meta"):
        os.remove(folderLoc + "/model.tflearn.meta")

def init(data, folderLoc):
    try:
        with open(folderLoc + "/data.pickle", "rb") as f:
            words, labels, training, output = pickle.load(f)
    except:
        words = []
        labels = []
        docs_x = []
        docs_y = []

        for intent in data["intents"]:
            for pattern in intent["patterns"]:
                wrds = nltk.word_tokenize(pattern)
                words.extend(wrds)
                docs_x.append(wrds)
                docs_y.append(intent["tag"])

            if intent["tag"] not in labels:
                labels.append(intent["tag"])

        words = [stemmer.stem(w.lower()) for w in words if w != "?"]
        words = sorted(list(set(words)))

        labels = sorted(labels)

        training = []
        output = []

        out_empty = [0 for _ in range(len(labels))]

        for x, doc in enumerate(docs_x):
            bag = []

            wrds = [stemmer.stem(w.lower()) for w in doc]

            for w in words:
                if w in wrds:
                    bag.append(1)
                else:
                    bag.append(0)

            output_row = out_empty[:]
            output_row[labels.index(docs_y[x])] = 1

            training.append(bag)
            output.append(output_row)


        training = numpy.array(training)
        output = numpy.array(output)

        with open(folderLoc + "/data.pickle", "wb") as f:
            pickle.dump((words, labels, training, output), f)

    ops.reset_default_graph()

    return words, labels, training, output

def modelLoad(training, output, folderLoc):
    net = tflearn.input_data(shape=[None, len(training[0])])
    net = tflearn.fully_connected(net, 8)
    net = tflearn.fully_connected(net, 8)
    net = tflearn.fully_connected(net, len(output[0]), activation="softmax")
    net = tflearn.regression(net)

    model = tflearn.DNN(net)

    try:
        model.load(folderLoc + "/model.tflearn")
    except:
        model = tflearn.DNN(net)
        model.fit(training, output, n_epoch=1000, batch_size=8, show_metric=True)
        model.save(folderLoc + "/model.tflearn")

    return model

def bag_of_words(s, words):
    bag = [0 for _ in range(len(words))]

    s_words = nltk.word_tokenize(s)
    s_words = [stemmer.stem(word.lower()) for word in s_words]

    for se in s_words:
        for i, w in enumerate(words):
            if w == se:
                bag[i] = 1
            
    return numpy.array(bag)

def checkModelFiles(folderLoc):
    hasCheckpoint = os.path.exists(folderLoc + "/checkpoint")
    hasModel = os.path.exists(folderLoc + "/model.tflearn.data-00000-of-00001")
    if hasCheckpoint and hasModel:
        return True
    else:
        return False

def mainInit():
    isMainFolderAvailable = checkModelFiles(mainModelFolder)
    isBackupFolderAvailable = checkModelFiles(backupModelFolder)

    global response_API
    response_API = requests.get(apiUrl)
    
    global data
    data = response_API.json()
    
    if not isMainFolderAvailable:
        words, labels, training, output = init(data, mainModelFolder)
        model = modelLoad(training, output, mainModelFolder)

    if not isBackupFolderAvailable:
        words, labels, training, output = init(data, backupModelFolder)
        model = modelLoad(training, output, backupModelFolder)
    
mainInit()

def messageChatBot(message):
    global response_API
    response_API = requests.get(apiUrl)
    
    global data
    data = response_API.json()

    words, labels, training, output = init(data, mainModelFolder)
    model = modelLoad(training, output, mainModelFolder)

    isMainFolderAvailable = checkModelFiles(mainModelFolder)

    if isMainFolderAvailable:
        words, labels, training, output = init(data, mainModelFolder)
        model = modelLoad(training, output, mainModelFolder)
    else:
        words, labels, training, output = init(data, backupModelFolder)
        model = modelLoad(training, output, backupModelFolder)

    returnMessages = ""
    results = model.predict([bag_of_words(message, words)])
    results_index = numpy.argmax(results)
    tag = labels[results_index]

    uniqueId = ""

    for intent in data["intents"]:
        if intent['tag'] == tag:
            responses = intent['responses']
            uniqueId = intent['uniqueId']
    
    returnMessages = random.choice(responses)
    return {"tag": tag, "uniqueId": uniqueId, "result": returnMessages}
