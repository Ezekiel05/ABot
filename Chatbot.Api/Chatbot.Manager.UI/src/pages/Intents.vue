<template>
  <div>
    <div class="row">
      <div class="col-12">
        <card>
          <div class="row col-12">
            <div class="col-6">
              <h5 class="card-category">Chatbot Intents detected from conversations</h5>
              <h2 class="card-title">Intents Manager</h2>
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
            </v-card>
          </div>
        </card>
      </div>
    </div>
    <v-dialog
      v-model="dialogPattern.show"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>Patterns</v-card-title>
        <v-divider></v-divider>
        <v-card-text style="padding-top:5px;">
          <v-card-title>
            Patterns
            <v-spacer></v-spacer>
            <v-text-field
              v-model="patternTable.search"
              append-icon="mdi-magnify"
              label="Search"
              single-line
              hide-details
            ></v-text-field>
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
        <v-divider></v-divider>
      </v-card>
    </v-dialog>
  </div>
</template>

<script>
import moment from 'moment';
import { chatbotApi } from '../router/chatbotApi';

export default {
  components: {
  },
  data() {
    return {
      dateRangePicker: false,
      intent_pagination_options: {},
      intentTable: {
        selectedId: 0,
        search: "",
        loading: false,
        totalCount: 0,
        headers: [
          { text: 'ID', value: 'id',  },
          { text: 'Tag', value: 'tag' },
          { text: 'Pattern', value: 'pattern', sortable: false },
          { text: 'Action', value: 'actions', sortable: false }
        ],
        values: []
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
      }
    }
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
    }
  },
  created() {
    this.initializeIntentTable();
  },
  methods: {
    initializeIntentTable() {
      this.intentTable.loading = true;
      chatbotApi.Intent.GetAllPaginated(
        this.intent_pagination_options,
      ).then(data => {
        this.intentTable.values = data.result;  
        this.intentTable.totalCount = data.total;
        this.intentTable.loading = false;
      });
    },

    setSelectedIntentId(item) {
      this.patternTable.selectedId = item.id;
      this.loadPatternsFromSelectedIntent();
    },

    loadPatternsFromSelectedIntent() {
      this.dialogPattern.show = true;
      this.patternTable.loading = true;
      chatbotApi.Pattern.GetAllPaginated(
        this.pattern_pagination_options,
        this.patternTable.selectedId
      ).then(data => {
        this.patternTable.values = data.result;  
        this.patternTable.totalCount = data.total;
        this.patternTable.loading = false;
      });
    }
  }
}
</script>
