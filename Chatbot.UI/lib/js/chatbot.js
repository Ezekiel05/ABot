let ChatBot = {
    cacheData: {},

    urls: {
        chatBot: "http://localhost:81/endpoint"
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
            });

            closeChat.off("click").on("click", () => {
                chat.form.css("display", "none");
                openChat.removeClass("hidden");
                closeChat.addClass("hidden");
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

        functions: {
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
                    
                    ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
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

                ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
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

            let cardTitleText = $("<h3>Chat</h3>");
            let cardTitle  = $("<div>")
                .addClass("card-title text-bg-primary")
                .append(cardTitleText);
            let cardHeader = $("<div>")
                .addClass("card-header bg-primary")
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
                .addClass("card-footer")
                .append(cardFooterContent);
                
            let formCard = $("<div>")
                .addClass("chatbot-form-container card border-primary")
                .append(cardHeader)
                .append(messages)
                .append(cardFooter);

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
            });
        }
    },

    initialize: () => {
        ChatBot.buttons.initialize();
        ChatBot.chat.initialize();
    }
};

$(() => ChatBot.initialize());