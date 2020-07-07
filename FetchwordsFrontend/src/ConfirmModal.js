import React from 'react';

class ConfirmModal extends React.Component {
    render() {
        return (<div className="confirmModal" style={{display: "none"}}>
            <h3 className="confirmModalTitle">Are you sure?</h3>
            <p className="confirmModalText">{this.props.modalText}</p>
            <button className="confirmModalBtn Left">OK</button>
            <button className="confirmModalBtn Right">CANCEL</button>
        </div>);
    }
}
export default ConfirmModal;