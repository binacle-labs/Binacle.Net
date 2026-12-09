# frozen_string_literal: true

require 'jekyll'
require 'jekyll-gtm'

module TagHelper
  def render_tag(tag_class, tag_name, markup, assigns = {})
    Liquid::Template.register_tag(tag_name, tag_class)
    Liquid::Template.parse("{% #{tag_name} #{markup} %}").render(assigns)
  end
end

RSpec.configure { |config| config.include TagHelper }
