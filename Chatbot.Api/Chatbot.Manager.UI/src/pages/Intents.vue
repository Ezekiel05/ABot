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
                <v-btn color="primary" @click="showAddNewIntent()">+ Add</v-btn>
                <v-btn
                  :loading="restartChatbotButton.loading"
                  :disabled="restartChatbotButton.loading"
                  color="error"
                  @click="restartChatbot()"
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
                  <v-btn @click="setSelectedIntentId(item)">
                    Show Patterns
                  </v-btn>
                </template>
                <template v-slot:[`item.responses`]="{ item }">
                  <v-btn @click="setSelectedIntentId(item)">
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
        <v-card-title class="text-h5">Are you sure you want to delete intent <q><b>{{ intentEdit.toDeleteItem.tag }}</b></q>?</v-card-title>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDeleteIntentDialog">Cancel</v-btn>
          <v-btn
            color="blue darken-1"
            text
            :loading="dialogDeleteIntent.saveLoading"
            @click="confirmDeleteIntent"
          >
            OK
          </v-btn>
          <v-spacer></v-spacer>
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
        <v-card-title class="text-h5">Are you sure you want to delete pattern <q><b>{{ patternEdit.toDeleteItem.text }}</b></q>?</v-card-title>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDeletePatternDialog">Cancel</v-btn>
          <v-btn
            color="blue darken-1"
            text
            :loading="dialogDeletePattern.saveLoading"
            @click="confirmDeletePattern"
          >
            OK
          </v-btn>
          <v-spacer></v-spacer>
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
      max-width="500px"
    >
      <v-card>
        <v-card-text style="padding-top:5px;">
          <v-card-title>
            Response Collection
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
          >
            <template v-slot:[`item.actions`]="{ item }">
              <v-icon
                small
                class="mr-2"
                @click="editItem(item)"
              >
                mdi-pencil
              </v-icon>
              <v-icon
                small
                @click="deleteItem(item)"
              >
                mdi-delete
              </v-icon>
            </template>
          </v-data-table>
        </v-card-text>
      </v-card>
    </v-dialog>
    <!-------------->

    <!--RESPONSE-ADD-->
    <!-------------->
    
    <!--RESPONSE-DELETE-->
    <!-------------->
    <!-------------->
  </div>
</template>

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
        show: false
      },
      pattern_pagination_options: {
        intentId: 0
      },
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
        show: false
      },
      responseCollection_pagination_options: {
        intentId: 0
      },
      responseCollectionTable: {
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
    }
  },
  computed: {
    intentAddOrEditTitle () {
      return this.intentEdit.editedIndex === -1 ? "Add Intent" : 'Edit Intent';
    },
    dialogAddIntent_Show () {
      return this.dialogAddIntent.show;
    },
    dialogDeleteIntent_Show () {
      return this.dialogDeleteIntent.show;
    },

    patternAddOrEditTitle () {
      return this.patternEdit.editedIndex === -1 ? "Add Pattern" : 'Edit Pattern';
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
  },
  created() {
    this.initializeIntentTable();
  },
  methods: {
    restartChatbot() {
      this.restartChatbotButton.loading = true;
      chatbotApi.Chatbot.Restart().then(() => {
        this.restartChatbotButton.loading = false;
      });
    },

    setSelectedIntentId(item) {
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
      chatbotApi.Pattern.GetAllPaginated(
        this.pattern_pagination_options,
        this.intentTable.selectedIntentId
      ).then(data => {
        if (data === undefined) {
          return;
        }
        this.patternTable.values = data.result;  
        this.patternTable.totalCount = data.total;
        this.patternTable.loading = false;
      });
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

    
  }
}
</script>
