# frozen_string_literal: true

require 'spec_helper'

RSpec.describe Jekyll::GTM::BodyTag, :aggregate_failures do
  it 'outputs the GTM noscript tag with the given ID' do
    output = render_tag(described_class, 'gtm_body', 'GTM-XXXX')
    expect(output).to include('GTM-XXXX')
    expect(output).to include('googletagmanager.com/ns.html')
  end

  it 'returns an empty string when the ID is blank' do
    output = render_tag(described_class, 'gtm_body_empty', '')
    expect(output.strip).to eq('')
  end
end
