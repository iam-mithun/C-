App Structure

src/
    actions/
            api.js (handle all http request)
            dCandidate.js (Redux actions & action creators)
            store.js (configure redux store)

    components/
            DCandidateForm.jsx (Form Operations)
            DCAndidates.jsx (list of records)
            useForm.jsx (handles common form operations)
    
    reducers/ 
            dCandidate.jsx
            index.js

App.jsx
main.jsx
index.css


packages to be installed:
            redux, react-redux, redux-thunk

action - create, update, delete, etc .data
reducers - 
store - 


component -> dispatch(action) -> reducer -> component


            