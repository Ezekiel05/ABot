<template>
  <div>
    <div class="row">
      <div class="col-12">
        <v-card>
          <div class="row col-12">
            <div class="col-6">
              <v-card-title>
                Intents Manager
              </v-card-title>
            </div>
            <div class="col-6">
              <div class="float-right">
                <!-- <v-btn color="warning" @click="checkstuff()">TEST i118n</v-btn> -->
                <v-btn color="primary" @click="showAddNewIntent()">+ Add</v-btn>
                <v-btn
                  :loading="restartChatbotButton.loading"
                  :disabled="restartChatbotButton.loading"
                  color="error"
                  @click="dialogChatbotRestart.show = true"
                >
                  Restart Bot
                </v-btn>
              </div>
            </div>
          </div>
          <div class="row col-12">
            <v-card class="col-12">
              <v-card-title>
                Intents
                <v-spacer></v-spacer>
                <v-text-field
                  v-model="intentTable.search"
                  append-icon="mdi-magnify"
                  label="Search"
                  single-line
                  hide-details
                  v-on:keyup.enter="initializeIntentTable"
                ></v-text-field>
              </v-card-title>
              <v-data-table
                :options.sync="intent_pagination_options"
                :headers="intentTable.headers"
                :items="intentTable.values"
                :items-per-page="10"
                :server-items-length="intentTable.totalCount"
                :loading="intentTable.loading"
                :footer-props="{
                  'items-per-page-options': [5, 10, 20, 50]
                }"
                class="elevation-1"
              >
                <template v-slot:[`item.pattern`]="{ item }">
                  <v-btn
                    rounded
                    color="warning"
                    @click="loadPatternsFromIntentId(item)">
                    Show Patterns
                  </v-btn>
                </template>
                <template v-slot:[`item.responses`]="{ item }">
                  <v-btn
                    rounded
                    color="success"
                    @click="loadResponseCollectionFromIntentId(item)">
                    Show Responses
                  </v-btn>
                </template>
                <template v-slot:[`item.actions`]="{ item }">
                  <v-icon
                    small
                    class="mr-2"
                    @click="showEditIntent(item)"
                  >
                    mdi-pencil
                  </v-icon>
                  <v-icon
                    small
                    @click="showDialogDeleteIntent(item)"
                  >
                    mdi-delete
                  </v-icon>
                </template>
              </v-data-table>
            </v-card>
          </div>
        </v-card>
      </div>
    </div>
    <!--INTENT-->
    <!--INTENT-ADD-->
    <v-dialog
      v-model="dialogAddIntent.show"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>{{ intentAddOrEditTitle }}</v-card-title>
        <v-divider></v-divider>
        <v-card-text style="padding-top:5px;">
          <v-form ref="form">
            <v-text-field
              label="Tag"
              outlined
              v-model="intentEdit.editedItem.tag"
            ></v-text-field>
          </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            color="blue darken-1"
            text
            v-on:click="dialogAddIntent.show = false"
          >
            Cancel
          </v-btn>
          <v-btn
           :loading="dialogAddIntent.saveLoading"
           :disabled="intentEdit.editedItem.tag == ''"
            color="blue darken-1"
            text
            v-on:click="saveIntent()"
          >
            Save
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->

    <!--INTENT-DELETE-->
    <v-dialog v-model="dialogDeleteIntent.show" max-width="500px">
      <v-card>
        <v-card-title>Delete Intent</v-card-title>
        <v-divider></v-divider>
        <v-card-title class="text-h5">Are you sure you want to delete intent <q><b>{{ intentEdit.toDeleteItem.tag }}</b></q>?</v-card-title>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDeleteIntentDialog">Cancel</v-btn>
          <v-btn
            color="red darken-1"
            text
            :loading="dialogDeleteIntent.saveLoading"
            @click="confirmDeleteIntent"
          >
            OK
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->
    <!-------------->

    <!--PATTERN-->
    <!--PATTERN-TABLE-->
    <v-dialog
      v-model="dialogPattern.show"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>
          <div class="row">
            <div class="col-9" style="padding-top: 25px;">Patterns for Intent &nbsp; <b><q>{{ dialogPattern.title }}</q></b></div>
            <div class="col-3">
              <v-btn
                icon
                class="ma-2 float-right"
                @click="dialogPattern.show = false"
              >
                <v-icon>mdi-close</v-icon>
              </v-btn>
            </div>
          </div>
        </v-card-title>
        <v-divider></v-divider>
        <v-card-text style="padding-top:5px;">
          <v-card-title>
            Patterns
            <v-spacer></v-spacer>
            <v-btn color="primary" @click="showAddNewPattern()">+ Add</v-btn>
          </v-card-title>
          <v-data-table
            :options.sync="pattern_pagination_options"
            :headers="patternTable.headers"
            :items="patternTable.values"
            :items-per-page="10"
            :server-items-length="patternTable.totalCount"
            :loading="patternTable.loading"
            :footer-props="{
              'items-per-page-options': [5, 10, 20, 50]
            }"
            class="elevation-1"
          >
            <template v-slot:[`item.actions`]="{ item }">
              <v-icon
                small
                class="mr-2"
                @click="showEditPattern(item)"
              >
                mdi-pencil
              </v-icon>
              <v-icon
                small
                @click="showDialogDeletePattern(item)"
              >
                mdi-delete
              </v-icon>
            </template>
          </v-data-table>
        </v-card-text>
      </v-card>
    </v-dialog>
    <!-------------->
    <!--PATTERN-ADD-->
    <v-dialog
      v-model="dialogAddPattern.show"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>{{ patternAddOrEditTitle }}</v-card-title>
        <v-divider></v-divider>
        <v-card-text style="padding-top:5px;">
          <v-form ref="form">
            <v-text-field
              label="Text"
              outlined
              v-model="patternEdit.editedItem.text"
            ></v-text-field>
          </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            color="blue darken-1"
            text
            v-on:click="dialogAddPattern.show = false"
          >
            Cancel
          </v-btn>
          <v-btn
           :loading="dialogAddPattern.saveLoading"
           :disabled="patternEdit.editedItem.text == ''"
            color="blue darken-1"
            text
            v-on:click="savePattern()"
          >
            Save
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->

    <!--PATTERN-DELETE-->
    <v-dialog v-model="dialogDeletePattern.show" max-width="500px">
      <v-card>
        <v-card-title>Delete Pattern</v-card-title>
        <v-divider></v-divider>
        <v-card-title class="text-h5">Are you sure you want to delete pattern <q><b>{{ patternEdit.toDeleteItem.text }}</b></q>?</v-card-title>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDeletePatternDialog">Cancel</v-btn>
          <v-btn
            color="red darken-1"
            text
            :loading="dialogDeletePattern.saveLoading"
            @click="confirmDeletePattern"
          >
            OK
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->

    <!-------------->
    <!--RESPONSE-->
    <!--RESPONSE-TABLE-->
    <v-dialog
      v-model="dialogResponseCollection.show"
      scrollable
      max-width="1200px"
    >
      <v-card>
        <v-card-title>
          <div class="row">
            <div class="col-9" style="padding-top: 25px;">Responses for Intent &nbsp; <b><q>{{ dialogResponseCollection.title }}</q></b></div>
            <div class="col-3">
              <v-btn
                icon
                class="ma-2 float-right"
                @click="dialogResponseCollection.show = false"
              >
                <v-icon>mdi-close</v-icon>
              </v-btn>
            </div>
          </div>
        </v-card-title>
        <v-divider></v-divider>
        <v-card-text class="col-12" style="padding-top:5px;">
          <div class="row">
            <div class="col-5" style="padding-top:5px;">
              <v-card-title>
                Possible Response
                <v-spacer></v-spacer>
                <v-btn
                  color="primary"
                  :loading="dialogResponseCollection.addCollectionLoading"
                  :disabled="dialogResponseCollection.addCollectionLoading"
                  @click="dialogAddResponseCollection.show = true">+ Add</v-btn>
              </v-card-title>
              <v-data-table
                :options.sync="responseCollection_pagination_options"
                :headers="responseCollectionTable.headers"
                :items="responseCollectionTable.values"
                :items-per-page="10"
                :server-items-length="responseCollectionTable.totalCount"
                :loading="responseCollectionTable.loading"
                :footer-props="{
                  'items-per-page-options': [5, 10, 20, 50]
                }"
                class="elevation-1"
                item-key="id"
                @click:row="loadResponseContentFromResponseId"
              >
                <template v-slot:[`item.selected`]="{ item }">
                  <v-icon style="color:green" v-if="responseCollectionTable.selectedId == item.id">
                    mdi-circle
                  </v-icon>
                </template>
                <template v-slot:[`item.isQuestion`]="{ item }">
                  <v-switch
                    v-model="item.isQuestion"
                    @click="updateQuestionFlag(item)"
                  ></v-switch>
                </template>
                <template v-slot:[`item.actions`]="{ item }">
                  <v-icon
                    small
                    @click="showDialogDeleteResponseCollection(item)"
                  >
                    mdi-delete
                  </v-icon>
                </template>
              </v-data-table>
            </div>
            <div class="col-7" style="padding-top:5px;">
              <v-card-title>
                Content
                <v-spacer></v-spacer>
                <v-btn
                  color="primary"
                  :disabled="responseCollectionTable.selectedId <= 0"
                  @click="showAddNewResponseContent"
                  >+ Add</v-btn>
              </v-card-title>
              <v-data-table
                :options.sync="responseContent_pagination_options"
                :headers="responseContentTable.headers"
                :items="responseContentTable.values"
                :items-per-page="10"
                :server-items-length="responseContentTable.totalCount"
                :loading="responseContentTable.loading"
                :footer-props="{
                  'items-per-page-options': [5, 10, 20, 50]
                }"
                class="elevation-1"
              >
                <template v-slot:[`item.actions`]="{ item }">
                  <v-icon
                    small
                    class="mr-2"
                    @click="showEditResponseContent(item)"
                  >
                    mdi-pencil
                  </v-icon>
                  <v-icon
                    small
                    @click="showDialogDeleteResponseContent(item)"
                  >
                    mdi-delete
                  </v-icon>
                </template>
              </v-data-table>
            </div>
          </div>
        </v-card-text>
      </v-card>
    </v-dialog>
    <!-------------->

    <!--RESPONSE-COLLECTION-ADD-->
    <v-dialog
      v-model="dialogAddResponseCollection.show"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>Add New Response Collection</v-card-title>
        <v-divider></v-divider>
        <v-card-title class="text-h5">
          Add new collection for Intent &nbsp; <b><q>{{ dialogResponseCollection.title }}</q></b>?
        </v-card-title>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            color="blue darken-1"
            text
            v-on:click="dialogAddResponseCollection.show = false"
          >
            Cancel
          </v-btn>
          <v-btn
           :loading="dialogAddResponseCollection.saveLoading"
            color="blue darken-1"
            text
            v-on:click="newResponseCollection()"
          >
            Add
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->

    <!--RESPONSE-ADD-->
    <v-dialog
      v-model="dialogAddResponseContent.show"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>{{ responseContentAddOrEditTitle }}</v-card-title>
        <v-divider></v-divider>
        <v-card-text style="padding-top:5px;">
          <v-form ref="form">
            <v-text-field
              label="Order Index"
              outlined
              v-model="responseContentEdit.editedItem.orderIndex"
              type="number"
            ></v-text-field>
            <v-textarea
              label="Content"
              outlined
              v-model="responseContentEdit.editedItem.responseText"
            ></v-textarea>
          </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn
            color="blue darken-1"
            text
            v-on:click="dialogAddResponseContent.show = false"
          >
            Cancel
          </v-btn>
          <v-btn
           :loading="dialogAddResponseContent.saveLoading"
           :disabled="responseContentEdit.editedItem.responseText == ''"
            color="blue darken-1"
            text
            v-on:click="saveResponseContent()"
          >
            Save
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->
    
    <!--RESPONSE-DELETE-->
    <v-dialog v-model="dialogDeleteResponseCollection.show" max-width="700px">
      <v-card>
        <v-card-title>Delete Response Collection</v-card-title>
        <v-divider></v-divider>
        <v-card-title class="text-h5">Are you sure you want to delete Response Collection <q><b>{{ responseCollectionEdit.toDeleteItem.id }}</b></q>?</v-card-title>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDeleteResponseCollectionDialog">Cancel</v-btn>
          <v-btn
            color="red darken-1"
            text
            :loading="dialogDeleteResponseCollection.saveLoading"
            @click="confirmDeleteResponseCollection"
          >
            OK
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-dialog v-model="dialogDeleteResponseContent.show" max-width="700px">
      <v-card>
        <v-card-title>Delete Response Content</v-card-title>
        <v-divider></v-divider>
        <v-card-title class="text-h5">Are you sure you want to delete Response <q><b>{{ responseContentEdit.toDeleteItem.responseText }}</b></q>?</v-card-title>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDeleteResponseContentDialog">Cancel</v-btn>
          <v-btn
            color="red darken-1"
            text
            :loading="dialogDeleteResponseContent.saveLoading"
            @click="confirmDeleteResponseContent"
          >
            OK
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->
    <!-------------->

    <!--CHATBOT RESTART-->
    <v-dialog v-model="dialogChatbotRestart.show" max-width="700px">
      <v-card>
        <v-card-title>Restart Chatbot</v-card-title>
        <v-divider></v-divider>
        <v-card-title class="text-h5">Are you sure you want to restart Chatbot?</v-card-title>
        <v-divider></v-divider>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="dialogChatbotRestart.show = false">No</v-btn>
          <v-btn
            color="red darken-1"
            text
            :loading="dialogChatbotRestart.saveLoading"
            @click="restartChatbot"
          >
            Yes
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <!-------------->
  </div>
</template>
<style>
  tr.v-data-table__selected {
    background: #18aef3 !important;
  }
</style>
<script>
import { chatbotApi } from '../router/chatbotApi';

export default {
  components: {
  },
  data() {
    return {
      restartChatbotButton: {
        loading: false
      },
      intent_pagination_options: {},
      intentTable: {
        selectedIntentId: 0,
        search: "",
        loading: false,
        totalCount: 0,
        headers: [
          { text: 'ID', value: 'id',  },
          { text: 'Unique ID', value: 'guid',  },
          { text: 'Tag', value: 'tag' },
          { text: 'Pattern', value: 'pattern', sortable: false },
          { text: 'Responses', value: 'responses', sortable: false },
          { text: 'Action', value: 'actions', sortable: false }
        ],
        values: []
      },
      dialogAddIntent: {
        show: false,
        saveLoading: false
      },
      dialogDeleteIntent: {
        show: false,
        saveLoading: false
      },
      intentEdit: {
        editedIndex: -1,
        editedItem: {
          id: 0,
          tag: ""
        },
        toDeleteItem: {
          id: 0,
          tag: ""
        },
        defaultItem: {
          id: 0,
          tag: ""
        }
      },


      dialogPattern: {
        show: false,
        title: ""
      },
      pattern_pagination_options: {},
      patternTable: {
        search: "",
        loading: false,
        totalCount: 0,
        headers: [
          { text: 'ID', value: 'id',  },
          { text: 'Text', value: 'text' },
          { text: 'Action', value: 'actions', sortable: false }
        ],
        values: []
      },
      dialogAddPattern: {
        show: false,
        saveLoading: false
      },
      dialogDeletePattern: {
        show: false,
        saveLoading: false
      },
      patternEdit: {
        editedIndex: -1,
        editedItem: {
          id: 0,
          intentId: 0,
          text: ""
        },
        toDeleteItem: {
          id: 0,
          intentId: 0,
          text: ""
        },
        defaultItem: {
          id: 0,
          intentId: 0,
          text: ""
        }
      },


      dialogResponseCollection: {
        show: false,
        title: "",
        addCollectionLoading: false
      },
      responseCollection_pagination_options: {},
      responseCollectionTable: {
        selectedId: 0,
        search: "",
        loading: false,
        totalCount: 0,
        headers: [
          { value: 'selected', sortable: false },
          { text: 'ID', value: 'id',  },
          { text: 'Content Count', value: 'contentText', sortable: false },
          { text: 'Is Question', value: 'isQuestion',  },
          { text: 'Action', value: 'actions', sortable: false }
        ],
        values: []
      },
      dialogAddResponseCollection: {
        show: false,
        saveLoading: false
      },
      dialogDeleteResponseCollection: {
        show: false,
        saveLoading: false
      },
      responseCollectionEdit: {
        editedIndex: -1,
        editedItem: {
          id: 0,
          intentId: 0,
          isQuestion: false
        },
        toDeleteItem: {
          id: 0,
          intentId: 0,
          isQuestion: false
        },
        defaultItem: {
          id: 0,
          intentId: 0,
          isQuestion: false
        }
      },


      responseContent_pagination_options: {},
      responseContentTable: {
        search: "",
        loading: false,
        totalCount: 0,
        headers: [
          { text: 'ID', value: 'id',  },
          { text: 'Response Id', value: 'responseId' },
          { text: 'Order Index', value: 'orderIndex' },
          { text: 'Response Text', value: 'responseText' },
          { text: 'Action', value: 'actions', sortable: false }
        ],
        values: []
      },
      dialogAddResponseContent: {
        show: false,
        saveLoading: false
      },
      dialogDeleteResponseContent: {
        show: false,
        saveLoading: false
      },
      responseContentEdit: {
        editedIndex: -1,
        editedItem: {
          id: 0,
          responseId: 0,
          orderIndex: 0,
          responseText: ""
        },
        toDeleteItem: {
          id: 0,
          responseId: 0,
          orderIndex: 0,
          responseText: ""
        },
        defaultItem: {
          id: 0,
          responseId: 0,
          orderIndex: 0,
          responseText: ""
        }
      },

      dialogChatbotRestart: {
        show: false,
        saveLoading: false
      }
    }
  },
  computed: {
    intentAddOrEditTitle () {
      return this.intentEdit.editedIndex === -1 ? "Add Intent" : 'Edit Intent';
    },

    patternAddOrEditTitle () {
      return this.patternEdit.editedIndex === -1 ? "Add Pattern" : 'Edit Pattern';
    },

    responseContentAddOrEditTitle () {
      return this.responseContentEdit.editedIndex === -1 ? "Add Content" : 'Edit Content';
    },

    dialogAddIntent_Show () {
      return this.dialogAddIntent.show;
    },
    dialogDeleteIntent_Show () {
      return this.dialogDeleteIntent.show;
    },

    dialogAddPattern_Show () {
      return this.dialogAddPattern.show;
    },
    dialogDeletePattern_Show () {
      return this.dialogDeletePattern.show;
    },

    dialogDeleteResponseCollection_Show () {
      return this.dialogDeleteResponseCollection.show;
    },

    dialogAddResponseContent_Show () {
      return this.dialogAddResponseContent.show;
    },

    dialogDeleteResponseContent_Show () {
      return this.dialogDeleteResponseContent.show;
    },

    dialogPattern_Show () {
      return this.dialogPattern.show;
    },

    dialogResponseCollection_Show () {
      return this.dialogResponseCollection.show;
    },
  },
  watch: {
    intent_pagination_options: {
      handler () {
        this.initializeIntentTable()
      },
      deep: true,
    },
    pattern_pagination_options: {
      handler () {
        this.loadPatternsFromSelectedIntent()
      },
      deep: true,
    },
    responseCollection_pagination_options: {
      handler () {
        this.loadResponseCollectionFromSelectedIntent()
      },
      deep: true,
    },
    responseContent_pagination_options: {
      handler () {
        if (this.responseCollectionTable.selectedId > 0) {
          this.loadResponseContentFromSelectedResponse()
        }
      },
      deep: true,
    },
    dialogAddIntent_Show (val) {
      val || this.closeIntentDialog();
    },
    dialogDeleteIntent_Show (val) {
      val || this.closeDeleteIntentDialog();
    },

    dialogAddPattern_Show (val) {
      val || this.closePatternDialog();
    },
    dialogDeletePattern_Show (val) {
      val || this.closeDeletePatternDialog();
    },

    dialogDeleteResponseCollection_Show (val) {
      val || this.closeDeleteResponseCollectionDialog();
    },

    dialogAddResponseContent_Show (val) {
      val || this.closeResponseContentDialog();
    },

    dialogDeleteResponseContent_Show (val) {
      val || this.closeDeleteResponseContentDialog();
    },

    dialogPattern_Show (val) {
      val || this.closePatternTable();
    },

    dialogResponseCollection_Show (val) {
      val || this.closeResponseCollectionTable();
    },
  },
  created() {
    this.initializeIntentTable();
  },
  methods: {
    restartChatbot() {
      this.restartChatbotButton.loading = true;
      this.dialogChatbotRestart.show = false;
      chatbotApi.Chatbot.Restart().then(() => {
        this.restartChatbotButton.loading = false;
      });
    },

    loadPatternsFromIntentId(item) {
      this.dialogPattern.title = item.tag;
      this.intentTable.selectedIntentId = item.id;
      this.loadPatternsFromSelectedIntent();
    },

    loadPatternsFromSelectedIntent() {
      this.dialogPattern.show = true;
      this.patternTable.loading = true;
      this.initializePatternTable();
    },

    /*****************************INTENTS*********************************/
    initializeIntentTable() {
      this.intent_pagination_options.search = this.intentTable.search;
      this.intentTable.loading = true;
      chatbotApi.Intent.GetAllPaginated(
        this.intent_pagination_options,
      ).then(data => {
        if (data === undefined) {
          return;
        }
        this.intentTable.values = data.result;  
        this.intentTable.totalCount = data.total;
        this.intentTable.loading = false;
      });
    },

    showAddNewIntent() {
      this.intentEdit.editedItem = Object.assign({}, this.intentEdit.defaultItem);
      this.dialogAddIntent.show = true;
    },

    showEditIntent(item) {
      this.intentEdit.editedIndex = this.intentTable.values.indexOf(item);
      this.intentEdit.editedItem = Object.assign({}, item);
      this.dialogAddIntent.show = true;
    },

    saveIntent() {
      this.dialogAddIntent.saveLoading = true;
      if (this.intentEdit.editedIndex > -1) {
        Object.assign(
          this.intentTable.values[this.intentEdit.editedIndex],
          this.intentEdit.editedItem
        );
      }
      chatbotApi.Intent.Save(this.intentEdit.editedItem).then(() =>
      {
        this.initializeIntentTable();
        this.closeIntentDialog();
      });
    },

    closeIntentDialog() {
      this.dialogAddIntent.show = false;
      this.$nextTick(() => {
        this.intentEdit.editedItem = Object.assign({}, this.intentEdit.defaultItem);
        this.intentEdit.editedIndex = -1;
        this.dialogAddIntent.saveLoading = false;
        this.$refs.form.reset();
      });
    },

    showDialogDeleteIntent(item) {
      this.intentEdit.editedIndex = this.intentTable.values.indexOf(item);
      this.intentEdit.editedItem = Object.assign({}, item);
      this.intentEdit.toDeleteItem = item;
      this.dialogDeleteIntent.show = true;
    },

    confirmDeleteIntent() {
      this.dialogDeleteIntent.saveLoading = true;
      chatbotApi.Intent.Delete(this.intentEdit.toDeleteItem.id).then(() =>
      {
        this.initializeIntentTable();
        this.closeDeleteIntentDialog();
      });
    },

    closeDeleteIntentDialog() {
      this.dialogDeleteIntent.show = false;
      this.dialogDeleteIntent.saveLoading = false;
      this.intentEdit.toDeleteItem = this.intentEdit.defaultItem;
      this.$nextTick(() => {
        this.intentEdit.editedItem = Object.assign({}, this.intentEdit.defaultItem);
        this.intentEdit.editedIndex = -1;
      });
    },
    /*******************************************************************/

    /*****************************PATTERNS*********************************/
    initializePatternTable() {
      this.pattern_pagination_options.search = this.patternTable.search;
      this.pattern_pagination_options.intentId = this.intentTable.selectedIntentId;
      chatbotApi.Pattern.GetAllPaginated(
        this.pattern_pagination_options
      ).then(data => {
        if (data === undefined) {
          return;
        }
        this.patternTable.values = data.result;  
        this.patternTable.totalCount = data.total;
        this.patternTable.loading = false;
      });
    },

    closePatternTable(){
      this.patternTable.values = [];
    },

    showAddNewPattern() {
      this.patternEdit.editedItem = Object.assign({}, this.patternEdit.defaultItem);
      this.patternEdit.editedItem.intentId = this.intentTable.selectedIntentId;
      this.dialogAddPattern.show = true;
    },

    showEditPattern(item) {
      this.patternEdit.editedIndex = this.patternTable.values.indexOf(item);
      this.patternEdit.editedItem = Object.assign({}, item);
      this.dialogAddPattern.show = true;
    },

    savePattern() {
      this.dialogAddPattern.saveLoading = true;
      if (this.patternEdit.editedIndex > -1) {
        Object.assign(
          this.patternTable.values[this.patternEdit.editedIndex],
          this.patternEdit.editedItem
        );
      }
      chatbotApi.Pattern.Save(this.patternEdit.editedItem).then(() =>
      {
        this.initializePatternTable();
        this.closePatternDialog();
      });
    },

    closePatternDialog() {
      this.dialogAddPattern.show = false;
      this.$nextTick(() => {
        this.patternEdit.editedItem = Object.assign({}, this.patternEdit.defaultItem);
        this.patternEdit.editedIndex = -1;
        this.dialogAddPattern.saveLoading = false;
        this.$refs.form.reset();
      });
    },

    showDialogDeletePattern(item) {
      this.patternEdit.editedIndex = this.patternTable.values.indexOf(item);
      this.patternEdit.editedItem = Object.assign({}, item);
      this.patternEdit.toDeleteItem = item;
      this.dialogDeletePattern.show = true;
    },

    confirmDeletePattern() {
      this.dialogDeletePattern.saveLoading = true;
      chatbotApi.Pattern.Delete(this.patternEdit.toDeleteItem.id).then(() =>
      {
        this.initializePatternTable();
        this.closeDeletePatternDialog();
      });
    },

    closeDeletePatternDialog() {
      this.dialogDeletePattern.show = false;
      this.dialogDeletePattern.saveLoading = false;
      this.patternEdit.toDeleteItem = this.patternEdit.defaultItem;
      this.$nextTick(() => {
        this.patternEdit.editedItem = Object.assign({}, this.patternEdit.defaultItem);
        this.patternEdit.editedIndex = -1;
      });
    },
    /*******************************************************************/

    /***********************RESPONSE COLLECTION*************************/
    loadResponseCollectionFromIntentId(item) {
      this.dialogResponseCollection.title = item.tag;
      this.intentTable.selectedIntentId = item.id;
      this.responseContentTable.values = [];
      this.loadResponseCollectionFromSelectedIntent();
    },

    loadResponseCollectionFromSelectedIntent() {
      this.dialogResponseCollection.show = true;
      this.responseCollectionTable.loading = true;
      this.initializeResponseCollectionTable();
    },

    initializeResponseCollectionTable() {
      this.responseCollection_pagination_options.intentId = this.intentTable.selectedIntentId;
      chatbotApi.Response.GetAllPaginated(
        this.responseCollection_pagination_options
      ).then(data => {
        if (data === undefined) {
          return;
        }
        this.responseCollectionTable.selectedId = 0;
        this.responseCollectionTable.values = data.result;  
        this.responseCollectionTable.totalCount = data.total;
        this.responseCollectionTable.loading = false;

        this.responseCollectionTable.selectedId = data.result[0].id;
        this.loadResponseContentFromSelectedResponse();
      });
    },

    closeResponseCollectionTable() {
      this.responseCollectionTable.values = [];
      this.responseContentTable.values = [];
    },

    newResponseCollection() {
      this.responseCollectionEdit.editedItem = Object.assign({}, this.responseCollectionEdit.defaultItem);
      this.responseCollectionEdit.editedIndex = -1;
      this.dialogAddResponseCollection.saveLoading = true;
      this.dialogResponseCollection.addCollectionLoading = true;
      this.responseCollectionEdit.editedItem.intentId = this.intentTable.selectedIntentId;

      chatbotApi.Response.Save(this.responseCollectionEdit.editedItem).then(() =>
      {
        this.initializeResponseCollectionTable();
        this.dialogResponseCollection.addCollectionLoading = false;
        this.dialogAddResponseCollection.show = false;
        this.dialogAddResponseCollection.saveLoading = false;
      });
    },

    updateQuestionFlag(item) {
      this.responseCollectionEdit.editedItem = Object.assign({}, item);
      this.responseCollectionEdit.editedItem.isQuestion = item.isQuestion;

      chatbotApi.Response.Save(this.responseCollectionEdit.editedItem).then(() =>
      {
        this.responseCollectionEdit.editedItem = Object.assign({}, this.responseCollectionEdit.defaultItem);
        this.responseCollectionEdit.editedIndex = -1;
      });
    },

    showDialogDeleteResponseCollection(item) {
      this.responseCollectionEdit.editedIndex = this.responseCollectionTable.values.indexOf(item);
      this.responseCollectionEdit.editedItem = Object.assign({}, item);
      this.responseCollectionEdit.toDeleteItem = item;
      this.dialogDeleteResponseCollection.show = true;
    },

    confirmDeleteResponseCollection() {
      console.log(this.responseCollectionEdit)
      this.dialogDeleteResponseCollection.saveLoading = true;
      chatbotApi.Response.Delete(this.responseCollectionEdit.toDeleteItem.id).then(() =>
      {
        this.initializeResponseCollectionTable();
        this.closeDeleteResponseCollectionDialog();
      });
    },

    closeDeleteResponseCollectionDialog() {
      this.dialogDeleteResponseCollection.show = false;
      this.dialogDeleteResponseCollection.saveLoading = false;
      this.responseCollectionEdit.toDeleteItem = this.responseCollectionEdit.defaultItem;
      this.$nextTick(() => {
        this.responseCollectionEdit.editedItem = Object.assign({}, this.responseCollectionEdit.defaultItem);
        this.responseCollectionEdit.editedIndex = -1;
      });
    },
    /*******************************************************************/

    /***********************RESPONSE Content*************************/
    loadResponseContentFromResponseId(item) {
      //row.select(true);
      if (item.id == this.responseCollectionTable.selectedId) {
        return;
      }

      this.responseCollectionTable.selectedId = item.id;
      this.loadResponseContentFromSelectedResponse();
    },

    loadResponseContentFromSelectedResponse() {
      this.responseContentTable.loading = true;
      this.initializeResponseContentTable();
    },

    initializeResponseContentTable() {
      this.responseContent_pagination_options.search = this.responseContentTable.search;
      this.responseContent_pagination_options.responseId = this.responseCollectionTable.selectedId;
      chatbotApi.ResponseContent.GetAllPaginated(
        this.responseContent_pagination_options
      ).then(data => {
        if (data === undefined) {
          return;
        }
        this.responseContentTable.values = data.result;  
        this.responseContentTable.totalCount = data.total;
        this.responseContentTable.loading = false;
      });
    },

    showAddNewResponseContent() {
      this.responseContentEdit.editedItem = Object.assign({}, this.responseContentEdit.defaultItem);
      this.responseContentEdit.editedItem.intentId = this.responseContentTable.selectedIntentId;
      this.responseContentEdit.editedItem.responseId = this.responseCollectionTable.selectedId;
      this.dialogAddResponseContent.show = true;
    },

    showEditResponseContent(item) {
      this.responseContentEdit.editedIndex = this.responseContentTable.values.indexOf(item);
      this.responseContentEdit.editedItem = Object.assign({}, item);
      this.dialogAddResponseContent.show = true;
    },

    saveResponseContent() {
      this.dialogAddResponseContent.saveLoading = true;
      if (this.responseContentEdit.editedIndex > -1) {
        Object.assign(
          this.responseContentTable.values[this.responseContentEdit.editedIndex],
          this.responseContentEdit.editedItem
        );
      }
      chatbotApi.ResponseContent.Save(this.responseContentEdit.editedItem).then(() =>
      {
        this.initializeResponseContentTable();
        this.closeResponseContentDialog();
      });
    },

    closeResponseContentDialog() {
      this.dialogAddResponseContent.show = false;
      this.$nextTick(() => {
        this.responseContentEdit.editedItem = Object.assign({}, this.responseContentEdit.defaultItem);
        this.responseContentEdit.editedIndex = -1;
        this.dialogAddResponseContent.saveLoading = false;
        this.$refs.form.reset();
      });
    },

    showDialogDeleteResponseContent(item) {
      this.responseContentEdit.editedIndex = this.responseContentTable.values.indexOf(item);
      this.responseContentEdit.editedItem = Object.assign({}, item);
      this.responseContentEdit.toDeleteItem = item;
      this.dialogDeleteResponseContent.show = true;
    },

    confirmDeleteResponseContent() {
      this.dialogDeleteResponseContent.saveLoading = true;
      chatbotApi.ResponseContent.Delete(this.responseContentEdit.toDeleteItem.id).then(() =>
      {
        this.initializeResponseContentTable();
        this.closeDeleteResponseContentDialog();
      });
    },

    closeDeleteResponseContentDialog() {
      this.dialogDeleteResponseContent.show = false;
      this.dialogDeleteResponseContent.saveLoading = false;
      this.responseContentEdit.toDeleteItem = this.responseContentEdit.defaultItem;
      this.$nextTick(() => {
        this.responseContentEdit.editedItem = Object.assign({}, this.responseContentEdit.defaultItem);
        this.responseContentEdit.editedIndex = -1;
      });
    },
    /*******************************************************************/

    // checkstuff(){
    //   this.i18n = this.$i18n;
    //   alert("this.i18n.locale: " + this.i18n.locale + "\nthis.$rtl.isRTL: " + this.$rtl.isRTL);
    // }
  }
}
</script>
