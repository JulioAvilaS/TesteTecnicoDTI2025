import React from 'react';
import type{ 
    InvitedLeadDto, 
    AcceptedLeadDto, 
} from '../types/Lead'; 
import { acceptLead, declineLead } from '../api/leadService'; 
import './LeadsCard.css';
import callIcon from '../assets/call.png';
import mailIcon from '../assets/mail.png';
import suitcaseIcon from '../assets/suitcase.png';
import locationIcon from '../assets/location.png';


type LeadCardProps = {
    lead: InvitedLeadDto | AcceptedLeadDto;
    showActions: boolean; 
    onActionSuccess: () => void; 
};

const LeadCard: React.FC<LeadCardProps> = ({ lead, showActions, onActionSuccess }) => {
    
    
    const handleAccept = async () => {
    if (!lead || !showActions) return;

    try {
        await acceptLead(lead.id); 

        onActionSuccess(); 
    } catch (error) {
        console.error('Error accepting lead:', error);
        alert('Error accepting lead. Please check the console.');
    }
};

const handleDecline = async () => {
    if (!lead || !showActions) return;
    
    try {
        await declineLead(lead.id); 
        
        alert(`Lead ${lead.id} declined.`);
        onActionSuccess(); 
    } catch (error) {
        console.error('Error when rejecting lead:', error);
        alert('Error when rejecting lead. Check the console.');
    }
};

    const isAccepted = 'finalPrice' in lead; 

    const dataOriginal = "2025-12-08T08:45:00";
    const data = new Date(dataOriginal);

    const formatada = data.toLocaleString('en-AU', {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit"
    });
    return (
        <div className={`lead-card ${isAccepted ? 'accepted' : 'pending'}`}>

             <div className="header-row">
                <div className="avatar-circle">{isAccepted ? lead.contactFullName.charAt(0) : lead.contactFirstName.charAt(0)}</div>
                <div>
                    <h3>{isAccepted ? lead.contactFullName : lead.contactFirstName}</h3>
                    <p className="date">{formatada}</p>
                </div>
            </div>

            <div className="info-row">
                <span className="icon"><img className="icon" src={locationIcon} alt="" /></span> {lead.suburb}
                <span className="divider"></span>
                <span className="icon"><img className="icon" src={suitcaseIcon} alt="" /></span> {lead.category}
                <span className="divider"></span>
                Job ID: {lead.id}
                <span className="divider"></span>

                {isAccepted && (
                    <span><strong>${(lead as AcceptedLeadDto).finalPrice?.toFixed(2)}</strong> Lead Invitation</span>
                )}
            </div>

            <p className="description">{lead.description}</p>
            
            {isAccepted && (
                <div className="contact-row">
                    <span className="orange"><img className="icon" src={callIcon} alt="" />{lead.contactPhoneNumber}</span>
                    <span className="divider"></span>
                    <span className="orange"><img className="icon" src={mailIcon} alt="" />{lead.contactEmail}</span>
                </div>
            )}

            <div className='header-row'>
                {showActions && (
                    <div className="card-actions">
                        <button className="btn-accept" onClick={handleAccept}>Accept</button>
                        <button className="btn-decline" onClick={handleDecline}>Decline</button>
                    </div>
                )}
                {!isAccepted && <span className='price'><strong >${lead.price.toFixed(2)}</strong> Lead Invitation</span>}
            </div>
        </div>
    );
};

export default LeadCard;