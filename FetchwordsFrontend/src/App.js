import React from 'react';
import './App.css';
import Header from './Header.js'
import NavigationModal from './NavigationModal.js'

function App() {
  return (
    <div className="App">
        <Header />
        <NavigationModal displayNavigation="none"/>
    </div>
  );
}

export default App;
