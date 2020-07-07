import React from 'react';

class ScoreBoard extends React.Component {
    render() { 
        return (<center>
            <span className="score" id="redScore" title="Red Spies Remaining">{this.props.redScore}</span>
            <span className="score" id="yellowScore" title="Bystanders Remaining">{this.props.yellowScore}</span>
            <span className="score" id="blackScore" title="Assassins Remaining">{this.props.blackScore}</span>
            <span className="score" id="blueScore" title="Blue Spies Remaining">{this.props.blueScore}</span>
        </center>);
    }
}
export default ScoreBoard;