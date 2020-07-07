import React from 'react';
import api from './api.js';

class GameTile extends React.Component {
    render() {
        return (
            <div cssClass="word" id={this.props.wordId} onClick={api}>
                <div>{this.props.word}</div>
            </div>
        );
    }
}
export default GameBoard;