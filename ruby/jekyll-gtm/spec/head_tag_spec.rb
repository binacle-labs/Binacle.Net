# frozen_string_literal: true

require 'spec_helper'

RSpec.describe Jekyll::GTM::HeadTag, :aggregate_failures do
  it 'outputs the GTM head script with the given ID' do
    output = render_tag(described_class, 'gtm_head', 'GTM-XXXX')
    expect(output).to include('GTM-XXXX')
    expect(output).to include('googletagmanager.com/gtm.js')
  end

  it 'returns an empty string when the ID is blank' do
    output = render_tag(described_class, 'gtm_head_empty', '')
    expect(output.strip).to eq('')
  end
end
