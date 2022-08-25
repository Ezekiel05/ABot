let ChatBot = {

    urls: {
        chatBot: "http://localhost/chatbotapi/chatbot/message",//"https://pythonclusters-84676-0.cloudclusters.net/endpoint",
        messageApi: "http://localhost/chatbotapi/Message",//"https://aspnetclusters-84691-0.cloudclusters.net/Message",
        generateSession: "http://localhost/chatbotapi/SessionInfo/generate",//"https://aspnetclusters-84691-0.cloudclusters.net/SessionInfo/generate",
        endSession: "http://localhost:5649/chatbotapi/SessionInfo/end",//"https://aspnetclusters-84691-0.cloudclusters.net/SessionInfo/end"
        submitFeedback: "http://localhost/chatbotapi/Feedback"
    },

    cache: {
        id: "abot-chat-history",
        chatMessageExpiration: 24, //hours
        sessionExpiration: 12, //hours

        functions: {
            showToConsole: () => {
                let storedObject = localStorage[ChatBot.cache.id];
                if (!storedObject) {
                    return;
                }

                let parsedObject = JSON.parse(storedObject);
                console.log(parsedObject);
            },

            save: () => {
                let objectToSave = {
                    sessionId: ChatBot.chat.session.id,
                    sessionExpiration: ChatBot.chat.session.expiration,
                    yesAnswerCount: ChatBot.chat.yesAnswerCount,
                    history: [],
                    isChatbotOpen: ChatBot.chat.isOpen
                };

                let history = ChatBot.chat.history;
                objectToSave.history = history;

                let objectString = JSON.stringify(objectToSave);
                localStorage[ChatBot.cache.id] = objectString;
            },

            reset: () => {
                localStorage.removeItem(ChatBot.cache.id);
            },

            load: () => {
                let storedObject = localStorage[ChatBot.cache.id];
                if (!storedObject) {
                    return;
                }

                let parsedObject = JSON.parse(storedObject);

                if (parsedObject != null) {
                    ChatBot.chat.session.id = parsedObject.sessionId;
                    ChatBot.chat.yesAnswerCount = parsedObject.yesAnswerCount;

                    let dateNow = new Date();
                    
                    if (parsedObject.sessionExpiration) {
                        let sessionExpiration = new Date(parsedObject.sessionExpiration);
                        if (dateNow < sessionExpiration) {
                            ChatBot.chat.isOpen = parsedObject.isChatbotOpen;
                            ChatBot.chat.session.expiration = sessionExpiration;
                        } else {
                            ChatBot.chat.session.functions.generate();
                            ChatBot.chat.isOpen = false;
                            ChatBot.chat.session.expiration = null;
                        }
                    } else {
                        ChatBot.chat.session.functions.generate();
                        ChatBot.chat.isOpen = false;
                        ChatBot.chat.session.expiration = null;
                    }

                    let history = parsedObject.history;

                    history.forEach(message => {
                        let expirationDate = new Date(message.expirationDate);

                        if (dateNow < expirationDate) {
                            ChatBot.chat.history.push(message);
                        }
                    });
                }
            }
        }
    },

    buttons: {
        openChat: $("<button>").addClass("btn btn-primary chatbot-open-button"),

        initialize: () => {
            let chat = ChatBot.chat;
            let body = $("body");
            let openChat = ChatBot.buttons.openChat;
            body.append(openChat); 

            openChat.off("click").on("click", () => {
                chat.form.css("display", "block");
                openChat.addClass("hidden");
                chat.isOpen = true;
                ChatBot.cache.functions.save();
                ChatBot.chat.functions.goToLatestMessages();

                if (ChatBot.chat.session.expiration == null) {
                    ChatBot.chat.session.functions.generate();
                }
            });
        }
    },

    chat: {
        endSessionModal: $("<div>").addClass("chatbot-modal"),
        feedbackModal: $("<div>").addClass("chatbot-modal"),
        helpModal: $("<div>").addClass("chatbot-modal"),
        form: $("<div>").addClass("bootstrap chat-popup"),
        textBox: $("<textarea>")
            .attr("type","text")
            .attr("placeholder", "Type message..")
            .attr("required", true),
        messages: $("<div>")
            .attr("id", "chatMessages")
            .addClass("row card-body"),
        sendButton: $("<button>").addClass("btn btn-primary send-button"),

        session: {
            previousId: null,
            id: null,
            expiration: null,

            functions: {
                generate: () => {
                    $.ajax({
                        type: "GET",
                        url: ChatBot.urls.generateSession,
                        success: (result) => {
                            ChatBot.chat.session.id = result.sessionId;
                            ChatBot.chat.session.expiration = new Date(result.expiration);
                            ChatBot.chat.functions.messageChatBot("initialize");
                        },
                        error: (xhr, ajaxOptions, thrownError) => {
                            
                        }
                    });
                },

                end: (events) => {
                    $.ajax({
                        type: "GET",
                        url: ChatBot.urls.endSession,
                        data: {
                            id: ChatBot.chat.session.id
                        },
                        success: events,
                        error: (xhr, ajaxOptions, thrownError) => {
                            
                        }
                    });
                }
            }
        },

        isPreviousMessageAQuestion: false,
        previousIntent: "",
        yesAnswerCount: 0,
        history: [],
        isOpen: false,

        functions: {
            reset: () => {
                ChatBot.chat.session.expiration = null;
                ChatBot.chat.isPreviousMessageAQuestion = false;
                ChatBot.chat.previousIntent = "";
                ChatBot.chat.yesAnswerCount = 0;
                ChatBot.chat.messages.html(null);
                ChatBot.chat.history = [];
                ChatBot.chat.textBox.val("");
            },

            closeChat: () => {
                let chat = ChatBot.chat;
                chat.form.css("display", "none");
                ChatBot.buttons.openChat.removeClass("hidden");
                chat.isOpen = false;
            },

            saveMessageToHistory: (buildMessageParams) => {
                buildMessageParams.expirationDate = new Date();
                let lengthOfExpiration = ChatBot.cache.chatMessageExpiration;
                buildMessageParams.expirationDate.setHours(
                    buildMessageParams.expirationDate.getHours() + lengthOfExpiration
                );

                let history = ChatBot.chat.history;
                history.push(buildMessageParams);
                ChatBot.cache.functions.save();
            },

            loadHistory: () => {
                let history = ChatBot.chat.history;
                if (history.length > 0) {
                    history.forEach((buildMessageParams) => {
                        ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
                    });
                }
            },

            goToLatestMessages: () => {
                let chatMessages = ChatBot.chat.messages;
                let chatMessagesElement = document.getElementById(chatMessages.attr("id"));
                chatMessagesElement.scrollTop = chatMessagesElement.scrollHeight;
            },

            updateMessageDisplay: () => {
                let chatMessages = ChatBot.chat.messages.children();
                let lastIndex = chatMessages.length - 1;
                
                if (lastIndex < 0) {
                    return;
                }

                let latestMessageParentContent = $(chatMessages[lastIndex]);
                let latestMessageContent = $(latestMessageParentContent).children()[0];
                let lastMessageBeforeLatestContent = $(chatMessages[lastIndex - 1]).children()[0];
                let lastTimeDisplayBeforeLatestContent = $(chatMessages[lastIndex - 1]).children()[1];
                
                if (!lastMessageBeforeLatestContent || !lastTimeDisplayBeforeLatestContent) {
                    return;
                }

                let isPreviousBot = $(lastMessageBeforeLatestContent).hasClass("is-bot-message");
                let isLatestBot = $(latestMessageContent).hasClass("is-bot-message");

                if (isPreviousBot != isLatestBot) {
                    return;
                }

                $(lastTimeDisplayBeforeLatestContent).css("display", "none");

                if (!isPreviousBot) {
                    return;
                } else {
                    $(lastMessageBeforeLatestContent.firstChild).css("visibility", "hidden");
                }
            },

            messageChatBot: (message) => {
                $.ajax({
                    type: "POST",
                    url: ChatBot.urls.chatBot,
                    data: JSON.stringify({
                        ChatMessage: message,
                        IsPreviousMessageAQuestion: ChatBot.chat.isPreviousMessageAQuestion,
                        IntentTag: ChatBot.chat.previousIntent,
                        YesAnswerCount: ChatBot.chat.yesAnswerCount,
                        EndOfQuestions: ChatBot.chat.previousIntent.includes("end_")
                    }),
                    headers: {
                        'Accept': 'application/json',
                        'Content-Type': 'application/json' 
                    },
                    success: (data) => {
                        ChatBot.chat.functions.botResponseInArray(data.result.responses);
                        ChatBot.chat.isPreviousMessageAQuestion = data.result.isQuestion;
                        ChatBot.chat.previousIntent = data.tag;
                        let isYesResponse = data.tag.includes("yes_");
                        ChatBot.chat.yesAnswerCount = isYesResponse ? ChatBot.chat.yesAnswerCount + 1 : ChatBot.chat.yesAnswerCount;
                        ChatBot.chat.yesAnswerCount = data.result.isQuestion ? ChatBot.chat.yesAnswerCount : 0;
                    },
                    error: (xhr, ajaxOptions, thrownError) => {
                        let errMessage = thrownError != "" ?
                            thrownError :
                            "Failed to communicate with chatbot. Please report to the dev. Thank you.";
                        ChatBot.chat.functions.botResponse(errMessage, true);
                    }
                });
            },

            botMessageTyping: () => {
                let chatMessages = ChatBot.chat.messages;
                let chatMessagePill = $("<div>").addClass("col-md-12 chat-message-pill");
                let messageChatHead = $("<span>").addClass("chat-head-dot");
                let messageContent = $('<span>')
                    .addClass("badge chat-message")
                    .addClass("text-bg-bot");
                let iconContent = $('<i>').addClass("fa-solid fa-circle");
                let messageContentDiv = $("<div>");

                messageContentDiv.addClass("is-bot-message");
                messageContentDiv.append(messageChatHead);
                messageContentDiv.append($("<span>   </span>"));

                messageContent
                    .append(iconContent.clone().addClass("fa-beat-fade dot1"))
                    .append(" ")
                    .append(iconContent.clone().addClass("fa-beat-fade dot2"))
                    .append(" ")
                    .append(iconContent.clone().addClass("fa-beat-fade dot3"));
                messageContentDiv.append(messageContent);
                chatMessagePill.append(messageContentDiv);
                chatMessages.append(chatMessagePill);

                let loadingMessage = chatMessages.children().last();
                ChatBot.chat.functions.goToLatestMessages();

                return loadingMessage;
            },

            botResponseInArray: (responses) => {
                let delayInMilliseconds = 3000; //3 seconds
                responses.forEach((response, index) => {
                    let loadingMessage;
                    setTimeout(() => {
                        loadingMessage = ChatBot.chat.functions.botMessageTyping();
                    }, (index + 1) * delayInMilliseconds);
                    
                    setTimeout(() => {
                        loadingMessage.remove();
                        ChatBot.chat.functions.botResponse(response, false);
                    }, (index + 2) * delayInMilliseconds);
                });
            },

            saveMessageToApi: (buildMessageParams) => {
                $.ajax({
                    type: "POST",
                    headers: {
                        'Accept': 'application/json',
                        'Content-Type': 'application/json' 
                    },
                    url: ChatBot.urls.messageApi,
                    data: JSON.stringify({
                        SessionInfoId: ChatBot.chat.session.id,
                        ChatMessage: buildMessageParams.message,
                        IsBot: buildMessageParams.isBot
                    }),
                    success: (response) => {
                        
                    },
                    error: (xhr, ajaxOptions, thrownError) => {
                        
                    }
                });
            },

            buildMessageToDisplay: (buildMessageParams) => {
                buildMessageParams.displayMessage = buildMessageParams.message;
                let chatMessages = ChatBot.chat.messages;
                let chatMessagePill = $("<div>").addClass("col-md-12 chat-message-pill");
                let messageChatHead = $("<span>").addClass("chat-head-dot");
                let messageContent = $("<span>").addClass("badge chat-message");
                let messageTime = $("<span>");
                let messageTimeDiv = $("<div>").addClass("message-time-display");
                let messageContentDiv = $("<div>");

                let messageSentTime = moment(buildMessageParams.date).format("hh:mm A");
                messageTime.append(messageSentTime);

                if (buildMessageParams.isBot && buildMessageParams.error) {
                    messageContent.addClass("text-bg-danger");
                } else if (buildMessageParams.isBot) {
                    messageContent.addClass("text-bg-bot");
                    ChatBot.chat.functions.parseBotResponse(buildMessageParams);
                } else {
                    messageContent.addClass("user-message text-bg-user");
                    messageTime.addClass("user");
                }
                
                messageContent.html(buildMessageParams.displayMessage);

                if (buildMessageParams.isBot) {
                    messageContentDiv.addClass("is-bot-message");
                    messageContentDiv.append(messageChatHead);
                    messageContentDiv.append($("<span>   </span>"));
                }

                messageContentDiv.append(messageContent);
                chatMessagePill.append(messageContentDiv);
                messageTimeDiv.append(messageTime);
                chatMessagePill.append(messageTimeDiv);
                chatMessages.append(chatMessagePill);

                ChatBot.chat.functions.updateMessageDisplay();
                ChatBot.chat.functions.goToLatestMessages();
                ChatBot.chat.functions.bindOptionEventOnResponseButtons();
            },

            bindOptionEventOnResponseButtons: () => {
                let btnRespOption = $(".bot-response-option");
                if (btnRespOption.length > 0) {
                    btnRespOption.each((_, button) => {
                        let btn = $(button);
                        btn.off("click").on("click", () => {
                            let buttonText = btn.text();
                            ChatBot.chat.functions.sendMessage(buttonText);
                        });
                    });
                }
            },

            sendMessage: (message = "") => {
                let textBox = ChatBot.chat.textBox;
                let messageToSend = message == "" ? textBox.val() : message;

                if (messageToSend != "") {
                    let buildMessageParams = {
                        date: new Date(),
                        isBot: false,
                        message: messageToSend,
                        error: null,
                        previousIntent: ChatBot.chat.previousIntent
                    };
                    
                    ChatBot.chat.functions.saveMessageToHistory(buildMessageParams);
                    ChatBot.chat.functions.saveMessageToApi(buildMessageParams);
                    ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
                    ChatBot.chat.functions.messageChatBot(messageToSend);
                    textBox.val("");
                    ChatBot.chat.isPreviousMessageAQuestion = false;
                    ChatBot.chat.previousIntent = "";
                }
            },

            parseBotResponse: (buildMessageParams) => {
                let optionString = "options:";
                let urlIndicator = "http";
                let emailIndicator = "email:";

                let parseButtonOptions = () => {
                    let optionListString = buildMessageParams.displayMessage.replace(optionString, "");
                    let optionsList = optionListString.split(";");
                    let optionsButtonList = [];

                    optionsList.forEach(option => {
                        let button = $("<button>")
                            .addClass("btn btn-outline-primary")
                            .addClass("bot-response-option")
                            .append(option);
                        optionsButtonList.push(button.prop("outerHTML"));
                        optionsButtonList.push("  ");
                    });

                    buildMessageParams.displayMessage = optionsButtonList.join("");
                };

                let parseUrl = () => {
                    let urlList = buildMessageParams
                        .displayMessage
                        .split(" ")
                        .filter(u => 
                            !u.includes("</a>") && 
                            !u.includes("src=") && 
                            u.includes(urlIndicator)
                        );

                    urlList.forEach(url => {
                        let urlHtml = $("<a>")
                            .attr("href", url)
                            .attr("target", "_blank")
                            .append(url);
                            
                        buildMessageParams.displayMessage = buildMessageParams.displayMessage.replace(url, urlHtml.prop("outerHTML"));
                    });
                };

                let parseEmail = () => {
                    let emailList = buildMessageParams.displayMessage.split(" ").filter(u => u.includes(emailIndicator));

                    emailList.forEach(email => {
                        let emailString = email.replace("email:", "");
                        let emailHtml = $("<a>")
                            .attr("href", "mailto:" + emailString)
                            .append(emailString);
                            
                        buildMessageParams.displayMessage = buildMessageParams.displayMessage.replace(email, emailHtml.prop("outerHTML"));
                    });
                };

                if (buildMessageParams.message.includes(optionString)) {
                    parseButtonOptions();
                }

                if (buildMessageParams.message.includes(urlIndicator)) {
                    parseUrl();
                }

                if (buildMessageParams.message.includes(emailIndicator)) {
                    parseEmail();
                }
            },

            botResponse: (response, error) => {
                let buildMessageParams = {
                    date: new Date(),
                    isBot: true,
                    message: response,
                    error: error,
                    previousIntent: ChatBot.chat.previousIntent
                };

                ChatBot.chat.functions.saveMessageToHistory(buildMessageParams);
                ChatBot.chat.functions.saveMessageToApi(buildMessageParams);
                ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
            }
        },

        buildEndSessionModal: () => {
            let modal = ChatBot.chat.endSessionModal;
            let feedbackModal = ChatBot.chat.feedbackModal;
            let modalContent = $("<div>").addClass("chatbot-modal-content");
            let modalButtonsContainer = $("<div>").css("float", "right");

            let message = $("<span>").append("Are you sure you want to end the conversation?");
            let btnYes = $("<button>")
                .addClass("btn btn-primary")
                .css("margin", "5px")
                .append("Yes");
            let btnNo = $("<button>")
                .addClass("btn btn-secondary")
                .css("margin", "5px")
                .append("No");

            let hideModal = () => {
                modal.css("display", "none");
            }

            let showFeedbackModal = () => {
                feedbackModal.css("display", "block");
            }

            btnYes.on('click', () => {
                showFeedbackModal();
                hideModal();
            });

            btnNo.on('click', () => {
                hideModal();
            });

            modalContent.append(message);
            modalContent.append($("<br/>"));

            modalButtonsContainer.append(btnYes);
            modalButtonsContainer.append(btnNo);
            modalContent.append(modalButtonsContainer);

            modal.append(modalContent);
            ChatBot.chat.form.append(modal);
        },

        buildFeedbackModal: () => {
            let feedback = {
                SessionId: '',
                Score: 0,
                Comment: ""
            };

            //Reacts
            /************************************************************************/
            let modal = ChatBot.chat.feedbackModal;
            let modalContent = $("<div>").addClass("chatbot-modal-content feedback-react");
            let modalButtonsContainer = $("<div>").addClass("row modal-container reacts");
            let messageReact = $("<h5>").css("text-align", "center").append("How would you rate your experience with ABot?");

            let btn1 = $("<button>")
                .attr("value", "1")
                .addClass("btn btn-primary bot-feedback feedback-angry")
                .append("&nbsp;");
            let react1 = $("<div>")
                .addClass("col-sm-2 chatbot-react-div")
                .append(btn1)
                .append($("<span>").append("Angry"));

            let btn2 = $("<button>")
                .attr("value", "2")
                .addClass("btn btn-primary bot-feedback feedback-dislike")
                .append("&nbsp;");
            let react2 = $("<div>")
                .addClass("col-sm-2 chatbot-react-div")
                .append(btn2)
                .append($("<span>").append("Dislike"));

            let btn3 = $("<button>")
                .attr("value", "3")
                .addClass("btn btn-primary bot-feedback feedback-neutral")
                .append("&nbsp;");
            let react3 = $("<div>")
                .addClass("col-sm-2 chatbot-react-div")
                .append(btn3)
                .append($("<span>").append("Neutral"));

            let btn4 = $("<button>")
                .attr("value", "4")
                .addClass("btn btn-primary bot-feedback feedback-like")
                .append("&nbsp;");
            let react4 = $("<div>")
                .addClass("col-sm-2 chatbot-react-div")
                .append(btn4)
                .append($("<span>").append("Like"));

            let btn5 = $("<button>")
                .attr("value", "5")
                .addClass("btn btn-primary bot-feedback feedback-love")
                .append("&nbsp;");
            let react5 = $("<div>")
                .addClass("col-sm-2 chatbot-react-div")
                .append(btn5)
                .append($("<span>").append("Love"));

            modalContent.append(messageReact);
            modalContent.append($("<br/>"));

            modalButtonsContainer.append(react1);
            modalButtonsContainer.append(react2);
            modalButtonsContainer.append(react3);
            modalButtonsContainer.append(react4);
            modalButtonsContainer.append(react5);
            modalContent.append(modalButtonsContainer);

            //Comment
            /************************************************************************/
            let modalCommentContainer = $("<div>").addClass("row modal-container comments hidden");
            let messageComment = $("<h6>").addClass("hidden").css("text-align", "center").append("Tell us about your experience.");

            let txtComment = $("<textarea>")
                .css("height", "110px")
                .attr("placeholder", "Type your comment..");

            let btnSubmitFeedback = $("<button>")
                .addClass("btn btn-primary hidden")
                .append("Submit");

            let btnFeedbackButtonContainer = $("<div>")
                .css("float", "right")
                .css("margin", "20px")
                .append(btnSubmitFeedback);

            modalContent.append(messageComment);
            modalContent.append($("<br/>"));

            modalCommentContainer.append(txtComment);
            modalContent.append(modalCommentContainer);
            modalContent.append(btnFeedbackButtonContainer);
    
            //Thank you message
            /************************************************************************/
            let modalThankYouContainer = $("<div>").addClass("row modal-container message hidden");
            let messageThankYou = $("<h5>").css("text-align", "center").append("Thank you!");
            let messageThankYouExt = $("<h7>")
                .addClass("hidden")
                .css("text-align", "center")
                .append("Your feedback is highly appreciated! \nThis will help us to further improve ABot.");

            modalThankYouContainer.append(messageThankYou);
            modalContent.append($("<br/>"));
            modalContent.append($("<br/>"));
            modalContent.append(modalThankYouContainer);
            modalContent.append(messageThankYouExt);
            /************************************************************************/
            modal.append(modalContent);
            ChatBot.chat.form.append(modal);

            let hideReactMessageAndOptions = () => {
                messageReact.addClass("hidden");
                modalButtonsContainer.addClass("hidden");
                modalContent
                    .removeClass("feedback-react")
                    .addClass("feedback-comment");
            };

            let showCommentAndSubmitButton = () => {
                messageComment.removeClass("hidden");
                modalCommentContainer.removeClass("hidden");
                btnSubmitFeedback.removeClass("hidden");
            };

            let hideCommentAndSubmitButton = () => {
                messageComment.addClass("hidden");
                modalCommentContainer.addClass("hidden");
                btnSubmitFeedback.addClass("hidden");
            };

            let showThankYouMessage = () => {
                hideCommentAndSubmitButton();
                modalThankYouContainer.removeClass("hidden");
                messageThankYouExt.removeClass("hidden");
            };

            let resetFeedback = () => {
                messageReact.removeClass("hidden");
                modalButtonsContainer.removeClass("hidden");
                modalContent
                    .removeClass("feedback-comment")
                    .addClass("feedback-react");

                messageComment.addClass("hidden");
                modalCommentContainer.addClass("hidden");
                btnSubmitFeedback.addClass("hidden");
                modalThankYouContainer.addClass("hidden");
                messageThankYouExt.addClass("hidden");
            };

            let feedbackBtns = $(".bot-feedback");

            if (feedbackBtns.length > 0) {
                feedbackBtns.each((_, button) => {
                    let btn = $(button);
                    btn.off("click").on("click", () => {
                        let buttonVal = btn.val();
                        feedback.SessionId = ChatBot.chat.session.id;
                        feedback.Score = parseInt(buttonVal);
                        hideReactMessageAndOptions();
                        showCommentAndSubmitButton();
                    });
                });
            }

            txtComment.on('input', () => {
                feedback.Comment = txtComment.val();
            });

            let hideModal = () => {
                modal.css("display", "none");
                resetFeedback();
            };

            document.addEventListener('click', function(e) {
                let endSessionContainer = ChatBot.chat.endSessionModal[0].getElementsByClassName("chatbot-modal-content")[0];
                let feedbackContainer = modalContent[0];
                let commentContainer = modalCommentContainer[0];

                if (
                    !endSessionContainer.contains(e.target) &&
                    !feedbackContainer.contains(e.target) &&
                    !commentContainer.contains(e.target) 
                ) {
                    hideModal();
                }
            });

            let closeEvents = () => {
                hideModal();
                txtComment.val("");
                ChatBot.chat.functions.closeChat();
                ChatBot.chat.functions.reset();
            };

            btnSubmitFeedback.on('click', () => {
                $.ajax({
                    type: "POST",
                    url: ChatBot.urls.submitFeedback,
                    data: JSON.stringify(feedback),
                    headers: {
                        'Accept': 'application/json',
                        'Content-Type': 'application/json' 
                    },
                    success: (result) => {
                        showThankYouMessage();
                        ChatBot.cache.functions.reset();
                        let delayInMilliseconds = 3000;

                        setTimeout(() => {
                            closeEvents();
                        }, delayInMilliseconds);
                    },
                    error: (xhr, ajaxOptions, thrownError) => {
                        
                    }
                });
            });
        },

        buildHelpModal: () => {
            let modal = ChatBot.chat.helpModal;
            let modalContent = $("<div>").addClass("chatbot-modal-content help");
            let modalButtonsContainer = $("<div>").css("float", "right");
            let messageString = "<b>About Me</b><br/>";
            messageString += "Hey there, klasmeyt! I am Amity Bot or ABot for short. ";
            messageString += "I am a wellness chatbot designed for the physical and psychological concerns of college students. ";
            messageString += "Since I am still in the development phase, for you to maximize my service, you are expected to chat with me in the English language throughout the conversation. <br/><br/>";

            messageString += "<b>Features</b><br/>";
            messageString += "As an artificially intelligent bot, I am capable of giving real-time guidance and health advice 24/7. ";
            messageString += "The wellness advices stored in my memory were validated by a registered nurse, physician, and psychologist. ";
            messageString += "I am also able to help you in scheduling online consultations with our university doctors and guidance counselors. ";
            messageString += "I adopt Kaizen principles in my system by asking for feedback from users.<br/><br/>";

            messageString += "<b>Limitations</b><br/>";
            messageString += "I am still in the process of learning therefore, my scope of physical discomfort and psychological distress are very limited. ";
            messageString += "For the physical scope, I am limited in answering queries about Physical Exhaustion, Neck Pain, Shoulder Pain, Back Pain, Muscle Pain, Headache, and Eye Strain. ";
            messageString += "On the other hand, my scope regarding psychological well-being only ranges from Stress, Anxiety, Panic Attack, Depression, and Suicidal Thoughts.";

            let message = $("<span>").append(messageString);

            let btnClose = $("<button>")
                .addClass("btn btn-secondary")
                .css("margin", "5px")
                .append("Close");

            let hideModal = () => {
                modal.css("display", "none");
            }

            btnClose.on('click', () => {
                hideModal();
            });

            modalContent.append(message);
            modalContent.append($("<br/>"));

            modalButtonsContainer.append(btnClose);
            modalContent.append(modalButtonsContainer);

            modal.append(modalContent);
            ChatBot.chat.form.append(modal);

            document.addEventListener('click', function(e) {
                let helpContainer = modalContent[0];
                let helpButton = $(".chatbot-dropdown-content").children()[0];
                if (
                    !helpContainer.contains(e.target) &&
                    !helpButton.contains(e.target) 
                ) {
                    hideModal();
                }
            });
        },

        buildForm: () => {
            let body = $("body");
            let chat = ChatBot.chat;
            let form = chat.form;
            let messages = chat.messages;
            let textbox = chat.textBox;
            let sendButton = chat.sendButton;
            let sendButtonIcon = $("<i>").addClass("fa-solid fa-paper-plane");
            sendButton.append(sendButtonIcon);

            let cardLogo = $("<div>").addClass("chat-head-dot");
            let cardLogoDiv = $("<div>")
                .addClass("chatbot-header-logo")
                .append(cardLogo);

            let cardTitleText = $("<h3>ABOT</h3>");
            let cardTitleTextDiv = $("<div>")
                .addClass("chatbot-header-title")
                .append(cardTitleText);

            let cardActionMinimize = $("<button>")
                .addClass("btn btn-light text-bg-light")
                .append(
                    $("<i>").addClass("fa fa-window-minimize")
                );
            let cardActionMinimizeDiv = $("<div>")
                .addClass("chatbot-header-action")
                .append(cardActionMinimize);

            let cardActionClose = $("<button>")
                .addClass("btn btn-light action text-bg-light")
                .append(
                    $("<i>").addClass("fa fa-times")
                );
            let cardActionCloseDiv = $("<div>")
                .addClass("chatbot-header-action")
                .append(cardActionClose);

            let cardActionToggle = $("<button>")
                .addClass("btn btn-light action text-bg-light dpToggle")
                .append(
                    $("<i>").addClass("fa fa-ellipsis-vertical")
                );

            let optionHelp = $("<a>")
                .attr("href", "#")
                .append("Help");

            optionHelp.on('click', () => {
                let modal = ChatBot.chat.helpModal;
                modal.css("display", "block");

                focusOutEvent();
            });

            let cardActionToggleContent = $("<div>")
                .attr("id", "chatDropdown")
                .addClass("chatbot-dropdown-content")
                .append(optionHelp);

            let cardActionToggleDiv = $("<div>")
                .addClass("chatbot-header-action-dropdown chatbot-dropdown")
                .append(cardActionToggle)
                .append(cardActionToggleContent);

            let cardTitleDiv = $("<div>")
                .addClass("row")
                .append(cardLogoDiv)
                .append(cardTitleTextDiv)
                .append(cardActionMinimizeDiv)
                .append(cardActionCloseDiv)
                .append(cardActionToggleDiv);

            let cardTitle  = $("<div>")
                .addClass("card-title")
                .append(cardTitleDiv);
            let cardHeader = $("<div>")
                .addClass("card-header")
                .append(cardTitle);

            let textBoxContainer = $("<div>")
                .addClass("col-xs-10")
                .addClass("col-sm-10")
                .addClass("col-md-10")
                .addClass("col-lg-10")
                .append(textbox);
            let sendButtonContainer = $("<div>")
                .addClass("col-xs-2")
                .addClass("col-sm-2")
                .addClass("col-md-2")
                .addClass("col-lg-2")
                .append(sendButton);
            let cardFooterContent = $("<div>")
                .addClass("row")
                .append(textBoxContainer)
                .append(sendButtonContainer);
            let cardFooter = $("<div>")
                .addClass("card-footer chatbot-footer")
                .append(cardFooterContent);
                
            let formCard = $("<div>")
                .addClass("chatbot-form-container card border-primary")
                .append(cardHeader)
                .append(messages)
                .append(cardFooter);

            cardActionMinimize.on("click", () => {
                ChatBot.chat.functions.closeChat();
                ChatBot.cache.functions.save();
            });

            cardActionClose.on("click", () => {
                let modal = ChatBot.chat.endSessionModal;
                modal.css("display", "block");
            });

            cardActionToggle.on("click", () => {
                document.getElementById("chatDropdown").classList.toggle("chatbot-show");
            });

            let focusOutEvent = () => {
                var dropdowns = document.getElementsByClassName("chatbot-dropdown-content");
                var i;
                for (i = 0; i < dropdowns.length; i++) {
                var openDropdown = dropdowns[i];
                    if (openDropdown.classList.contains('chatbot-show')) {
                        openDropdown.classList.remove('chatbot-show');
                    }
                }
            };

            document.addEventListener('click', function(e) {
                let dropdownContent = $(".chatbot-dropdown-content")[0];
                
                if (
                    !dropdownContent.contains(e.target) && 
                    !cardActionToggle[0].contains(e.target)
                ){
                    focusOutEvent();
                }
            });

            form.append(formCard);
            body.append(form);
        },

        initialize: () => {
            let chat = ChatBot.chat;
            chat.buildForm();
            chat.buildEndSessionModal();
            chat.buildFeedbackModal();
            chat.buildHelpModal();
            
            chat.textBox.keypress((e) => { 
                var key = e.which;
                let enterKey = 13;
                if (key === enterKey) {
                    chat.sendButton.click();
                    return false;  
                }
            });

            chat.sendButton.on("click", () => {
                ChatBot.chat.functions.sendMessage();
                ChatBot.cache.functions.save();
            });

            ChatBot.cache.functions.load();

            if (ChatBot.chat.isOpen) {
                ChatBot.chat.form.css("display", "block");
                ChatBot.buttons.openChat.addClass("hidden");
                ChatBot.chat.functions.goToLatestMessages();
            }

            ChatBot.chat.functions.loadHistory();
        }
    },

    initialize: () => {
        ChatBot.buttons.initialize();
        ChatBot.chat.initialize();
    }
};

$(() => ChatBot.initialize());