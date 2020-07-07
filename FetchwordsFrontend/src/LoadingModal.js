import React from 'react';

class LoadingModal extends React.Component {
    render() {
        return (<div id="loadingModal" style={{display: this.props.display}}>
            <h1>Loading...</h1>
            <center>
                <div className="loader"></div>
            </center>
        </div>);
    }
}
export default LoadingModal;