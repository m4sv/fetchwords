import React from 'react';
import ReactDOM from 'react-dom';
import Header from './Header.js';
import NavigationModal from './NavigationModal.js';
import GameBoard from './GameBoard.js';
import * as serviceWorker from './serviceWorker';
import './index.css';
import './styles/hamburgers.css';
import './styles/loader.css';
import './styles/scoreAndMenus.css';
import './styles/styles.css';

ReactDOM.render(
    <React.StrictMode>
        <Header />
        <NavigationModal displayNavigation="none"/>
        <GameBoard />
    </React.StrictMode>,
    document.body
);

serviceWorker.unregister();