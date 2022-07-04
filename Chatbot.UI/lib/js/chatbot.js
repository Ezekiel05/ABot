let ChatBot = {
    cache: {
        id: "abot-chat-history",
        chatExpiration: 1, //within the day, as default
        functions: {
            save: (updateExpiration = false) => {
                let expirationDate = new Date();
                let hours = ChatBot.cache.chatExpiration;

                if (updateExpiration) {
                    expirationDate.setDate(expirationDate.getDate() + hours);
                } else {
                    let storedObject = localStorage[ChatBot.cache.id];
                    if (!storedObject) {
                        return; 
                    }

                    let parsedObject = JSON.parse(storedObject);
                    expirationDate = parsedObject.dateOfExpiration;
                }

                let objectToSave = {
                    dateOfExpiration: expirationDate,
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

                let dateNow = new Date();
                let expirationDate = new Date(parsedObject.dateOfExpiration);

                if (dateNow > expirationDate) {
                    ChatBot.cache.functions.reset();
                    return;
                }

                if (parsedObject != null) {
                    ChatBot.chat.history = parsedObject.history;
                    ChatBot.chat.isOpen = parsedObject.isChatbotOpen;
                }
            }
        }
    },

    urls: {
        chatBot: "/chatbot/endpoint",
        messageApi: "http://localhost:5649/message"//"/chatbotmessage/message"
    },

    buttons: {
        openChat: $("<button>").addClass("btn btn-primary chatbot-open-button"),
        closeChat: $("<button>").addClass("btn btn-danger chatbot-close-button hidden"),

        initialize: () => {
            let chat = ChatBot.chat;

            let body = $("body");
            let icon = $("<i>");

            let openChat = ChatBot.buttons.openChat;
            let openIcon = icon.clone();
            openIcon.addClass("fa-solid fa-message");
            openChat.append(openIcon);

            let closeChat = ChatBot.buttons.closeChat;
            let closeIcon = icon.clone();
            closeIcon.addClass("fa-solid fa-circle-xmark");
            closeChat.append(closeIcon);

            body.append(openChat);
            body.append(closeChat);

            openChat.off("click").on("click", () => {
                chat.form.css("display", "block");
                openChat.addClass("hidden");
                closeChat.removeClass("hidden");
                chat.isOpen = true;
                ChatBot.cache.functions.save();
                ChatBot.chat.functions.goToLatestMessages();
            });

            closeChat.off("click").on("click", () => {
                chat.form.css("display", "none");
                openChat.removeClass("hidden");
                closeChat.addClass("hidden");
                chat.isOpen = false;
                ChatBot.cache.functions.save();
            });
        }
    },

    chat: {
        form: $("<div>").addClass("chat-popup"),
        textBox: $("<textarea>")
            .attr("type","text")
            .attr("placeholder", "Type message..")
            .attr("required", true),
        messages: $("<div>")
            .attr("id", "chatMessages")
            .addClass("row card-body"),
        sendButton: $("<button>").addClass("btn btn-primary"),

        history: [],
        isOpen: false,

        functions: {
            saveMessageToHistory: (buildMessageParams) => {
                let history = ChatBot.chat.history;
                history.push(buildMessageParams);
                ChatBot.cache.functions.save();
            },

            loadHistory: () => {
                ChatBot.cache.functions.load();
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

            messageChatBot: (message) => {
                $.ajax({
                    type: "GET",
                    url: ChatBot.urls.chatBot,
                    data: {
                        message: message
                    },
                    success: (response) => {
                        ChatBot.chat.functions.botResponse(response, false);
                    },
                    error: (xhr, ajaxOptions, thrownError) => {
                        let errMessage = thrownError != "" ?
                            thrownError :
                            "Failed to communicate with chatbot. Please report to the dev. Thank you.";
                        ChatBot.chat.functions.botResponse(errMessage, true);
                    }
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
                        StudentId: "testId",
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
                let chatMessages = ChatBot.chat.messages;
                let chatMessagePill = $("<div>").clone();
                let messageContent = $("<span>").clone();

                chatMessagePill.addClass("col-md-12 chat-message-pill");
                messageContent.addClass("badge chat-message");

                if (buildMessageParams.isBot && buildMessageParams.error) {
                    messageContent.addClass("text-bg-danger");
                } else if (buildMessageParams.isBot) {
                    messageContent.addClass("text-bg-secondary");
                } else {
                    messageContent.addClass("user-message text-bg-primary");
                }

                messageContent.html(buildMessageParams.message);
                chatMessagePill.append(messageContent);
                chatMessages.append(chatMessagePill);

                let chatMessagesElement = document.getElementById(chatMessages.attr("id"));
                chatMessagesElement.scrollTop = chatMessagesElement.scrollHeight;
            },

            sendMessage: () => {
                let textBox = ChatBot.chat.textBox;
                let messageToSend = textBox.val();

                if (messageToSend != "") {
                    let buildMessageParams = {
                        isBot: false,
                        message: messageToSend,
                        error: null
                    };
                    
                    ChatBot.chat.functions.saveMessageToHistory(buildMessageParams);
                    ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
                    ChatBot.chat.functions.saveMessageToApi(buildMessageParams);
                    ChatBot.chat.functions.messageChatBot(messageToSend);
                    textBox.val("");
                }
            },

            botResponse: (response, error) => {
                let buildMessageParams = {
                    isBot: true,
                    message: response,
                    error: error
                };

                ChatBot.chat.functions.saveMessageToHistory(buildMessageParams);
                ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
                ChatBot.chat.functions.saveMessageToApi(buildMessageParams);
                ChatBot.cache.functions.save(true);
            }
        },

        buildForm: () => {
            let initialChatbotMessage = "Hi! I'm a chatbot :3";

            let body = $("body");
            let chat = ChatBot.chat;
            let form = chat.form;
            let messages = chat.messages;
            let textbox = chat.textBox;
            let sendButton = chat.sendButton;
            let sendButtonIcon = $("<i>").addClass("fa-solid fa-paper-plane");
            sendButton.append(sendButtonIcon);

            let cardLogo = $("<i>").addClass("fa-solid fa-paper-plane");
            let cardLogoDiv = $("<div>")
                .addClass("chatbot-header-logo")
                .append(cardLogo);

            let cardTitleText = $("<h3>ABot</h3>");
            let cardTitleTextDiv = $("<div>")
                .addClass("chatbot-header-title")
                .append(cardTitleText);

            let cardActionMinimize = $("<button>")
                .addClass("btn btn-light action text-bg-light")
                .append(
                    $("<i>").addClass("fa fa-window-minimize")
                );
            let cardActionClose = $("<button>")
                .addClass("btn btn-light action text-bg-light")
                .append(
                    $("<i>").addClass("fa fa-times")
                );
            let cardActionsDiv = $("<div>")
                .addClass("chatbot-header-action")
                .append(cardActionMinimize)
                .append(cardActionClose);

            let cardTitleDiv = $("<div>")
                .addClass("row")
                .append(cardLogoDiv)
                .append(cardTitleTextDiv)
                .append(cardActionsDiv);

            let cardTitle  = $("<div>")
                .addClass("card-title")
                .append(cardTitleDiv);
            let cardHeader = $("<div>")
                .addClass("card-header")
                .append(cardTitle);

            let cardBodyText = $("<span>")
                .addClass("badge chat-message text-bg-secondary")
                .append(initialChatbotMessage);
            let cardBodyContent  = $("<div>")
                .addClass("col-md-12 chat-message-pill")
                .append(cardBodyText);
            messages.append(cardBodyContent);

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
                ChatBot.buttons.closeChat.click();
            });

            cardActionClose.on("click", () => {
                ChatBot.buttons.closeChat.click();
            });

            form.append(formCard);
            body.append(form);
        },

        initialize: () => {
            let chat = ChatBot.chat;
            chat.buildForm();
            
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
                ChatBot.cache.functions.save(true);
            });
        }
    },

    initialize: () => {
        ChatBot.buttons.initialize();
        ChatBot.chat.initialize();
        ChatBot.chat.functions.loadHistory();
        if (ChatBot.chat.isOpen) {
            ChatBot.chat.form.css("display", "block");
            ChatBot.buttons.openChat.addClass("hidden");
            ChatBot.buttons.closeChat.removeClass("hidden");
            ChatBot.chat.functions.goToLatestMessages();
        }
    }
};

$(() => ChatBot.initialize());